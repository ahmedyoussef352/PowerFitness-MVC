using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProjectGym.DataAccess.Data.Seeder;
using ProjectGym.DataAccess.Entities.Identity;
using ProjectGym.Presentation.Models.Administration;

namespace ProjectGym.Presentation.Controllers;

[Authorize(Roles = "Admin,SuperAdmin")]
public sealed class UserAccountsController(UserManager<ApplicationUser> userManager, ILogger<UserAccountsController> logger) : Controller
{
    private const string UserAccountEmail = "user@gym.com";

    [HttpGet]
    public IActionResult Create() => View(new CreateUserViewModel { Email = UserAccountEmail });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateUserViewModel model)
    {
        model.Email = UserAccountEmail;
        ModelState.Remove(nameof(model.Email));
        if (!ModelState.IsValid)
        {
            var fields = ModelState.Where(x => x.Value?.Errors.Count > 0).Select(x => x.Key);
            logger.LogWarning("User account creation validation failed for fields {Fields}", string.Join(", ", fields));
            return View(model);
        }
        var email = UserAccountEmail;
        if (await userManager.FindByEmailAsync(email) is not null)
        {
            logger.LogWarning("User account creation rejected because the email is already registered");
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
            logger.LogWarning("User account creation failed with Identity errors {ErrorCodes}", string.Join(",", created.Errors.Select(e => e.Code)));
            foreach (var error in created.Errors) ModelState.AddModelError(string.Empty, error.Description);
            return View(model);
        }
        var assigned = await userManager.AddToRoleAsync(user, IdentityRoleNames.User);
        if (!assigned.Succeeded)
        {
            logger.LogError("Could not assign User role to newly created account {UserId}: {ErrorCodes}", user.Id, string.Join(",", assigned.Errors.Select(e => e.Code)));
            await userManager.DeleteAsync(user);
            foreach (var error in assigned.Errors) ModelState.AddModelError(string.Empty, error.Description);
            return View(model);
        }

        logger.LogInformation("Staff {Actor} created user account {UserId} ({Email})", User.Identity?.Name, user.Id, email);
        TempData["Success"] = "User account created successfully.";
        return RedirectToAction("Index", "Dashboard");
    }
}

