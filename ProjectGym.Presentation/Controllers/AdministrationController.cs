using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProjectGym.DataAccess.Data.Seeder;
using ProjectGym.DataAccess.Entities.Identity;
using ProjectGym.Presentation.Models.Administration;
using System.Globalization;
using System.Text.RegularExpressions;

namespace ProjectGym.Presentation.Controllers;

[Authorize(Roles = "SuperAdmin")]
public sealed class AdministrationController(
    UserManager<ApplicationUser> userManager,
    IWebHostEnvironment environment,
    ILogger<AdministrationController> logger) : Controller
{
    private const string AdminAccountEmail = "admin@gym.com";
    private static readonly Regex LogEntryRegex = new(
        @"(?<timestamp>\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2}\.\d{3} [+-]\d{2}:\d{2}) \[(?<level>[A-Z]{3})\] (?<message>.*?)(?=\s\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2}\.\d{3} [+-]\d{2}:\d{2} \[|\z)",
        RegexOptions.Compiled | RegexOptions.Singleline);

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var admins = await userManager.GetUsersInRoleAsync(IdentityRoleNames.Admin);
        var model = admins.OrderBy(u => u.FullName).Select(u => new AdminAccountViewModel
        {
            Id = u.Id,
            FullName = u.FullName,
            Email = u.Email ?? string.Empty,
            IsActive = !u.LockoutEnabled || u.LockoutEnd is null || u.LockoutEnd <= DateTimeOffset.UtcNow
        }).ToList();
        return View(model);
    }

    [HttpGet]
    public IActionResult CreateAdmin() => View(new CreateAdminViewModel { Email = AdminAccountEmail });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateAdmin(CreateAdminViewModel model)
    {
        model.Email = AdminAccountEmail;
        ModelState.Remove(nameof(model.Email));
        if (!ModelState.IsValid)
        {
            var fields = ModelState.Where(x => x.Value?.Errors.Count > 0).Select(x => x.Key);
            logger.LogWarning("Admin account creation validation failed for fields {Fields}", string.Join(", ", fields));
            return View(model);
        }
        var email = AdminAccountEmail;
        if (await userManager.FindByEmailAsync(email) is not null)
        {
            logger.LogWarning("Admin account creation rejected because the email is already registered");
            ModelState.AddModelError(nameof(model.Email), "An account with this email already exists.");
            return View(model);
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FullName = model.FullName.Trim(),
            EmailConfirmed = true,
            LockoutEnabled = true
        };
        var created = await userManager.CreateAsync(user, model.Password);
        if (!created.Succeeded)
        {
            logger.LogWarning("Admin account creation failed with Identity errors {ErrorCodes}", string.Join(",", created.Errors.Select(e => e.Code)));
            foreach (var error in created.Errors) ModelState.AddModelError(string.Empty, error.Description);
            return View(model);
        }

        var assigned = await userManager.AddToRoleAsync(user, IdentityRoleNames.Admin);
        if (!assigned.Succeeded)
        {
            logger.LogError("Could not assign Admin role to newly created account {AdminId}: {ErrorCodes}", user.Id, string.Join(",", assigned.Errors.Select(e => e.Code)));
            await userManager.DeleteAsync(user);
            foreach (var error in assigned.Errors) ModelState.AddModelError(string.Empty, error.Description);
            return View(model);
        }

        logger.LogWarning("SuperAdmin {Actor} created Admin account {AdminId} ({Email})", User.Identity?.Name, user.Id, email);
        TempData["Success"] = "Admin account created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleAdmin(Guid id)
    {
        var admin = await userManager.FindByIdAsync(id.ToString());
        if (admin is null || !await userManager.IsInRoleAsync(admin, IdentityRoleNames.Admin)) return NotFound();
        if (admin.Id.ToString() == userManager.GetUserId(User))
        {
            TempData["Error"] = "You cannot deactivate your own account.";
            return RedirectToAction(nameof(Index));
        }

        var deactivate = !admin.LockoutEnd.HasValue || admin.LockoutEnd <= DateTimeOffset.UtcNow;
        if (!admin.LockoutEnabled)
        {
            var enabled = await userManager.SetLockoutEnabledAsync(admin, true);
            if (!enabled.Succeeded)
            {
                TempData["Error"] = string.Join(" ", enabled.Errors.Select(e => e.Description));
                return RedirectToAction(nameof(Index));
            }
        }
        var result = await userManager.SetLockoutEndDateAsync(admin,
            deactivate ? DateTimeOffset.UtcNow.AddYears(100) : null);
        if (!result.Succeeded)
        {
            TempData["Error"] = string.Join(" ", result.Errors.Select(e => e.Description));
            return RedirectToAction(nameof(Index));
        }
        logger.LogWarning("SuperAdmin {Actor} {Action}d Admin account {AdminId}", User.Identity?.Name, deactivate ? "deactivate" : "activate", admin.Id);
        TempData["Success"] = deactivate ? "Admin account deactivated." : "Admin account activated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> AuditLogs(string? search, string? level, CancellationToken cancellationToken)
    {
        var page = new AuditLogsViewModel { Search = search, Level = level };
        var logDirectory = Path.Combine(environment.ContentRootPath, "Logs");
        var latestLog = Directory.Exists(logDirectory)
            ? Directory.GetFiles(logDirectory, "log-*.txt").OrderByDescending(System.IO.File.GetLastWriteTimeUtc).FirstOrDefault()
            : null;
        if (latestLog is null) return View(page);

        try
        {
            await using var stream = new FileStream(
                latestLog,
                FileMode.Open,
                FileAccess.Read,
                FileShare.ReadWrite | FileShare.Delete);
            using var reader = new StreamReader(stream);
            var content = await reader.ReadToEndAsync(cancellationToken);
            var parsed = LogEntryRegex.Matches(content)
                .Cast<Match>()
                .Select(match =>
                {
                    var levelCode = match.Groups["level"].Value;
                    var details = match.Groups["message"].Value.Trim();
                    if (!DateTimeOffset.TryParse(match.Groups["timestamp"].Value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var timestamp))
                        timestamp = DateTimeOffset.MinValue;
                    return new AuditLogEntryViewModel
                    {
                        Timestamp = timestamp,
                        Level = levelCode,
                        LevelLabel = levelCode switch { "ERR" => "Error", "FTL" => "Critical", "WRN" => "Warning", "DBG" => "Debug", _ => "Information" },
                        Category = GetLogCategory(details),
                        Summary = GetLogSummary(details),
                        Details = details
                    };
                })
                .Where(IsRelevantLog)
                .OrderByDescending(entry => entry.Timestamp)
                .ToList();

            if (!string.IsNullOrWhiteSpace(level))
                parsed = parsed.Where(entry => entry.Level.Equals(level, StringComparison.OrdinalIgnoreCase)).ToList();
            if (!string.IsNullOrWhiteSpace(search))
                parsed = parsed.Where(entry => $"{entry.Category} {entry.Summary} {entry.Details}".Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();

            page = new AuditLogsViewModel
            {
                Entries = parsed.Take(300).ToArray(),
                Search = search,
                Level = level,
                TotalCount = parsed.Count
            };
            return View(page);
        }
        catch (IOException exception)
        {
            logger.LogWarning(exception, "Could not read the active application log file {LogFile}", latestLog);
            TempData["Error"] = "The log file is currently unavailable. Please refresh in a moment.";
            return View(page);
        }
    }

    private static bool IsRelevantLog(AuditLogEntryViewModel entry)
    {
        if (entry.Details.StartsWith("HTTP ", StringComparison.OrdinalIgnoreCase))
            return Regex.IsMatch(entry.Details, @"responded\s+[45]\d\d\b", RegexOptions.IgnoreCase);
        return entry.Level is "WRN" or "ERR" or "FTL" ||
               Regex.IsMatch(entry.Details, @"created|updated|deleted|cancelled|booked|attended|failed|rejected|deactivated|activated|validation", RegexOptions.IgnoreCase);
    }

    private static string GetLogCategory(string message)
    {
        if (message.Contains("member", StringComparison.OrdinalIgnoreCase)) return "Member";
        if (message.Contains("trainer", StringComparison.OrdinalIgnoreCase)) return "Trainer";
        if (message.Contains("membership", StringComparison.OrdinalIgnoreCase)) return "Membership";
        if (message.Contains("booking", StringComparison.OrdinalIgnoreCase) || message.Contains("session", StringComparison.OrdinalIgnoreCase)) return "Session / Booking";
        if (message.Contains("admin", StringComparison.OrdinalIgnoreCase) || message.Contains("user account", StringComparison.OrdinalIgnoreCase)) return "Account";
        if (message.Contains("plan", StringComparison.OrdinalIgnoreCase)) return "Plan";
        if (message.StartsWith("HTTP ", StringComparison.OrdinalIgnoreCase)) return "Web request";
        return "System";
    }

    private static string GetLogSummary(string message)
    {
        if (message.Contains("validation failed", StringComparison.OrdinalIgnoreCase)) return "Data validation failed";
        if (message.Contains("email is already taken", StringComparison.OrdinalIgnoreCase) || message.Contains("email already exists", StringComparison.OrdinalIgnoreCase) || message.Contains("email is already registered", StringComparison.OrdinalIgnoreCase)) return "Email address is already in use";
        if (message.Contains("phone number is already taken", StringComparison.OrdinalIgnoreCase) || message.Contains("phone number already exists", StringComparison.OrdinalIgnoreCase)) return "Phone number is already in use";
        if (message.Contains("created", StringComparison.OrdinalIgnoreCase)) return "Created successfully";
        if (message.Contains("updated", StringComparison.OrdinalIgnoreCase)) return "Updated successfully";
        if (message.Contains("soft-deleted", StringComparison.OrdinalIgnoreCase) || message.Contains("deleted successfully", StringComparison.OrdinalIgnoreCase)) return "Deleted successfully";
        if (message.Contains("cancelled", StringComparison.OrdinalIgnoreCase)) return "Cancelled";
        if (message.Contains("booked", StringComparison.OrdinalIgnoreCase)) return "Booked successfully";
        if (message.Contains("attended", StringComparison.OrdinalIgnoreCase)) return "Attendance recorded";
        if (message.Contains("deactivated", StringComparison.OrdinalIgnoreCase)) return "Account deactivated";
        if (message.Contains("activated", StringComparison.OrdinalIgnoreCase)) return "Account activated";
        if (message.Contains("failed", StringComparison.OrdinalIgnoreCase) || message.Contains("rejected", StringComparison.OrdinalIgnoreCase)) return "Operation failed";
        if (message.StartsWith("HTTP ", StringComparison.OrdinalIgnoreCase)) return "Web request failed";
        return message;
    }
}
