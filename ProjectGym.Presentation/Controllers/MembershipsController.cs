using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProjectGym.BusinessLogic.Servies.MemberShipServ;
using ProjectGym.BusinessLogic.ViewModel.MemberShip;

namespace ProjectGym.Presentation.Controllers;

[Authorize(Roles = "Admin,SuperAdmin")]
public class MembershipsController(IMemberShipService memberships) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await memberships.GetAllAsync(cancellationToken);
        if (result.IsFailure)
        {
            TempData["Error"] = result.Error ?? "Cannot load memberships.";
            return View(Array.Empty<IndexMemberShipViewModel>());
        }
        return View(result.Value);
    }

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        await LoadLookupsAsync(null, cancellationToken);
        return View(new CreateMemberShipViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateMemberShipViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await LoadLookupsAsync(model, cancellationToken);
            return View(model);
        }
        var result = await memberships.CreateAsync(model, cancellationToken);
        if (result.IsFailure)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Could not create membership.");
            await LoadLookupsAsync(model, cancellationToken);
            return View(model);
        }
        TempData["Success"] = "Membership created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, CancellationToken cancellationToken)
    {
        var result = await memberships.CancelAsync(id, cancellationToken);
        TempData[result.IsSuccess ? "Success" : "Error"] = result.IsSuccess ? "Membership cancelled." : result.Error;
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadLookupsAsync(CreateMemberShipViewModel? model, CancellationToken cancellationToken)
    {
        var members = await memberships.GetMembersAsync(cancellationToken);
        var plans = await memberships.GetPlansAsync(cancellationToken);
        ViewBag.Members = new SelectList(members.Value ?? [], "Id", "Name", model?.MemberId);
        ViewBag.Plans = new SelectList(plans.Value ?? [], "Id", "Name", model?.PlanId);
    }
}


