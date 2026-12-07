using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectGym.BusinessLogic.Servies.Dashboard;

namespace ProjectGym.Presentation.Controllers
{
    public class HomeController(IDashboardService dashboardService) : Controller
    {
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var result = await dashboardService.GetHomePageStatistics(cancellationToken: cancellationToken);
            ViewData["Title"] = "Home";
            return View(result.Value);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [AllowAnonymous]
        public IActionResult AccessDenied(string returnUrl = null)
        {
            ViewData["Title"] = "Access Denied";
            ViewData["ReturnUrl"] = returnUrl;
            Response.StatusCode = StatusCodes.Status403Forbidden;
            return View();
        }

    }
}
