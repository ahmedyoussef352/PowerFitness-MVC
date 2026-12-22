using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProjectGym.BusinessLogic.ViewModel.Login;
using ProjectGym.DataAccess.Entities.Identity;

namespace ProjectGym.Presentation.Controllers;

public class AccountController(SignInManager<ApplicationUser> signInManager) : Controller
{
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToLocal(returnUrl);

        return View(
            new LoginViewModel { ReturnUrl = returnUrl }
            );
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = await signInManager.UserManager.FindByEmailAsync(model.Email.Trim());
        if (user is null)
        {
            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View(model);
        }

        var result = await signInManager.PasswordSignInAsync(
            user.UserName!, model.Password, model.RememberMe, lockoutOnFailure: true);

        if (result.Succeeded)
        {
            if (await signInManager.UserManager.IsInRoleAsync(user, "User"))
                return RedirectToAction("Index", "Home");
            return RedirectToLocal(model.ReturnUrl);
        }

        var errorMessage = result.IsLockedOut
            ? "Your account is locked. Please try again later."
            : "Invalid email or password.";
        ModelState.AddModelError(string.Empty, errorMessage);

        return View(model);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    private IActionResult RedirectToLocal(string? returnUrl)
        => User.IsInRole("User")
            ? RedirectToAction("Index", "Home")
            : !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? LocalRedirect(returnUrl)
            : RedirectToAction("Index", "Home");


    [HttpGet]
    public IActionResult AccessDenied()
    {
        ViewData["Title"] = "Access Denied";

        Response.StatusCode = StatusCodes.Status403Forbidden;

        return View();
    }
}


