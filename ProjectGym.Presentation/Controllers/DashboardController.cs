using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProjectGym.BusinessLogic.Servies.Dashboard;
using ProjectGym.DataAccess.Data.Seeder;
using ProjectGym.DataAccess.Entities.Identity;
using ProjectGym.Presentation.Models.Administration;

namespace ProjectGym.Presentation.Controllers;

[Authorize(Roles = "Admin,SuperAdmin")]
public sealed class DashboardController(IDashboardService dashboardService, UserManager<ApplicationUser> userManager) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await dashboardService.GetHomePageStatistics(cancellationToken: cancellationToken);
        ViewData["Title"] = "Dashboard";
        if (User.IsInRole(IdentityRoleNames.SuperAdmin))
        {
            var admins = await userManager.GetUsersInRoleAsync(IdentityRoleNames.Admin);
            ViewBag.AdminAccounts = admins.OrderBy(a => a.FullName).Select(a => new AdminAccountViewModel
            {
                Id = a.Id,
                FullName = a.FullName,
                Email = a.Email ?? string.Empty,
                IsActive = !a.LockoutEnabled || a.LockoutEnd is null || a.LockoutEnd <= DateTimeOffset.UtcNow
            }).ToList();
        }

        var users = await userManager.GetUsersInRoleAsync(IdentityRoleNames.User);
        ViewBag.UserAccounts = users.OrderBy(user => user.FullName).Select(user => new AccountSummaryViewModel
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            IsActive = !user.LockoutEnabled || user.LockoutEnd is null || user.LockoutEnd <= DateTimeOffset.UtcNow
        }).ToList();

        return View(result.Value);
    }
}
