using Gymy.BusinessLogic.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProjectGym.BusinessLogic.Servies;
using ProjectGym.BusinessLogic.ViewModel.Session;
using ProjectGym.Presentation.Controllers.ExtentionMethod;

namespace ProjectGym.Presentation.Controllers
{
[Authorize(Roles = "Admin,SuperAdmin")]
    public class SessionsController(ISessionService sessions) : Controller
    {
        // Trainers View
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)

        => this.ViewIndexOrEmpty(await sessions.GetAllAsync(cancellationToken), " Could not load Session ");

        public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
        {
            return this.ViewDetailsOrRedirect(await sessions.GetDetailsById(id, cancellationToken), "Could not Find Session");
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken cancellationToken)
        {
            var categories = await sessions.GetCategoriesAsync(cancellationToken);

            return View(new SessionCreateVeiwModel()
            {
                Categories = categories.Value!,
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SessionCreateVeiwModel model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                await LoadCreateLookupsAsync(model, cancellationToken);
                return View(model);
            }

            Result result = await sessions.CreateAsync(model, cancellationToken);

            if (!result.IsSuccess)
            {
                ModelState.AddModelError(string.Empty, result.Error ?? "Cannot create Session.");
                TempData["Error"] = "Cannot Create Session.";
                await LoadCreateLookupsAsync(model, cancellationToken);
                return View(model);
            }

            TempData["Success"] = "Session Created Successfully.";
            return RedirectToAction(nameof(Index));
        }



        [HttpGet]
        public async Task<IActionResult> Edit
            (int id, CancellationToken cancellationToken)
        {
            var result = await sessions.GetForEditById(id, cancellationToken);

            if (!result.IsSuccess || result.Value == null)
            {
                TempData["Error"] = "Cannot Edit Session.";

                return RedirectToAction(nameof(Index));
            }
            await LoadEditLookupAsync(result.Value, cancellationToken);
            return View(result.Value);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit
           (int id, EditSessionViewModel model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                await LoadEditLookupAsync(model, cancellationToken);
                return View(model);
            }

            Result result = await sessions.UpdateAsync(id, model, cancellationToken);

            if (!result.IsSuccess)
            {
                ModelState.AddModelError(string.Empty, result.Error ?? "Cannot Edit Session.");
                TempData["Error"] = "Cannot Edit Session.";
                await LoadEditLookupAsync(model, cancellationToken);
                return View(model);
            }

            TempData["Success"] = "Session Created Successfully.";
            return RedirectToAction(nameof(Index));
        }




        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var session = await sessions.GetForDeleteAsync(id, cancellationToken);
            if (!session.IsSuccess || session.Value is null)
            {
                TempData["Error"] = session.Error ?? "Could not find session.";
                return RedirectToAction(nameof(Index));
            }
            return View(session.Value);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
        {
            var result = await sessions.DeleteAsync(id, cancellationToken);

            if (!result.IsSuccess)
            {
                ModelState.AddModelError(string.Empty, result.Error ?? "Cannot delete session.");
                TempData["Error"] = "Cannot Delete Session.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = "Session Deleted Successfully.";
            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public async Task<IActionResult> TrainersByCategory
            (int categoryId, CancellationToken cancellationToken)
        {
            var result = await sessions.TrainersByCategoryAsync(categoryId, cancellationToken);
            if (result.IsFailure)
                return BadRequest(new { error = result.Error });
            return Json(result.Value);

        }

        private async Task LoadEditLookupAsync(EditSessionViewModel model, CancellationToken cancellationToken)
        {
            var trainersResult = await sessions.TrainersByCategoryAsync(model.CategoryId, cancellationToken);

            model.Trainers = trainersResult.IsSuccess && trainersResult.Value is not null
                ? trainersResult.Value
                : Array.Empty<TrainerLookupItem>();
        }

        private async Task LoadCreateLookupsAsync(SessionCreateVeiwModel model, CancellationToken cancellationToken)
        {
            var categoriesResult = await sessions.GetCategoriesAsync(cancellationToken);
            var categories = categoriesResult.IsSuccess && categoriesResult.Value is not null
                ? categoriesResult.Value
                : Array.Empty<CategoryLookupItem>();

            model.Categories = categories;
            ViewBag.Categories = categories.Select(c => new SelectListItem
            {
                Text = c.Name,
                Value = c.Id.ToString(),
                Selected = c.Id == model.CategoryId
            }).ToList();

            if (model.CategoryId > 0)
            {
                var trainersResult = await sessions.TrainersByCategoryAsync(model.CategoryId, cancellationToken);
                model.Trainers = trainersResult.IsSuccess && trainersResult.Value is not null
                    ? trainersResult.Value
                    : Array.Empty<TrainerLookupItem>();
            }
            else
            {
                model.Trainers = Array.Empty<TrainerLookupItem>();
            }
        }
    }
}


