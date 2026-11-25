using Microsoft.AspNetCore.Mvc;
using ProjectGym.BusinessLogic.Servies.MemberShipServ;
using ProjectGym.BusinessLogic.ViewModel.MemberShip;

namespace ProjectGym.Presentation.Controllers
{

    public class MembershipsController(IMemberShipService memberships) : Controller
    {
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var result = await memberships.GetAllAsync(cancellationToken);
            if (!result.IsSuccess)
            {
                TempData["Error"] = result.Error ?? "Cannot load members.";
                return View(new List<IndexMemberShipViewModel>());
            }
            return View(result.Value);
        }
    }
}
