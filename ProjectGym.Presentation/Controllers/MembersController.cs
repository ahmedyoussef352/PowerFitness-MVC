using Gymy.BusinessLogic.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectGym.BusinessLogic.Attachment;
using ProjectGym.BusinessLogic.Servies.Member;
using ProjectGym.BusinessLogic.ViewModel.Members;

namespace ProjectGym.Presentation.Controllers
{
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class MembersController(IMemberService members, IMemberImportService memberImportService, IAttachmentService attachmentService, ILogger<MembersController> logger) : Controller
    {
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var result = await members.GetAllAsync(cancellationToken);

            if (!result.IsSuccess)
            {
                TempData["Error"] = result.Error ?? "Cannot load members.";
                return View(new List<MemberIndexViewModel>());
            }

            return View(result.Value);
        }

        // Add Member View
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Add Member
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                LogValidationFailure("Create");
                return View(model);
            }

            Result result = await members.CreateAsync(model, cancellationToken);

            if (!result.IsSuccess)
            {
                ModelState.AddModelError(string.Empty, result.Error ?? "Cannot create member.");
                TempData["Error"] = "Cannot Create Member.";
                return View(model);
            }

            TempData["Success"] = "Member Created Successfully.";
            return RedirectToAction(nameof(Index));
        }

        // Import Members View
        [HttpGet]
        public IActionResult Import()
        {
            return View(new ImportMembersViewModel());
        }

        // Import Members
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Import(ImportMembersViewModel model, CancellationToken cancellationToken)
        {
            if (model.File is null || model.File.Length == 0)
            {
                logger.LogWarning("Member import validation failed: no Excel file was uploaded");
                ModelState.AddModelError(string.Empty, "Choose an Excel file first.");
                return View(new ImportMembersViewModel());
            }

            var extension = Path.GetExtension(model.File.FileName).ToLowerInvariant();
            if (extension is not (".xlsx" or ".xlsm"))
            {
                logger.LogWarning("Member import validation failed: unsupported file extension {Extension}", extension);
                ModelState.AddModelError(string.Empty, "Only .xlsx files are allowed.");
                return View(new ImportMembersViewModel());
            }

            await using var stream = model.File.OpenReadStream();

            var result = await memberImportService.ImportAsync(stream, cancellationToken);

            if (!result.IsSuccess || result.Value is null)
            {
                ModelState.AddModelError(string.Empty, result.Error ?? "The import failed.");
                TempData["Error"] = "Cannot Import Members.";
                return View(new ImportMembersViewModel());
            }

            TempData["Success"] = result.Value.ImportedCount > 0
                ? $"Imported {result.Value.ImportedCount} members, {result.Value.FailedCount} rejected."
                : "Nothing was imported, check the errors below.";

            return View(result.Value);
        }
        // Member Details
        public async Task<IActionResult> MemberDetails(int id, CancellationToken cancellationToken)
        {
            var result = await members.GetByIdAsync(id, cancellationToken);

            if (!result.IsSuccess || result.Value == null)
            {
                return NotFound();
            }

            return View(result.Value);
        }

        // Get Member Health Record
        [HttpGet]
        public async Task<IActionResult> MemberHealthRecord(int id, CancellationToken cancellationToken)
        {
            var result = await members.GetHealthRecordAsync(id, cancellationToken);

            if (!result.IsSuccess || result.Value == null)
            {
                return NotFound();
            }

            return View(result.Value);
        }

        // Get Edit Member View
        [HttpGet]
        public async Task<IActionResult> EditMember(int id, CancellationToken cancellationToken)
        {
            var result = await members.GetForUpdateAsync(id, cancellationToken);

            if (!result.IsSuccess || result.Value == null)
            {
                return NotFound();
            }

            return View(result.Value);
        }

        // Post Edit Member
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditMember([FromRoute] int id, EditMemberViewModel model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                LogValidationFailure("Edit", id);
                return View(model);
            }

            var result = await members.UpdateAsync(id, model, cancellationToken);

            if (!result.IsSuccess)
            {
                ModelState.AddModelError(string.Empty, result.Error ?? "Cannot update member.");
                TempData["Error"] = "Cannot Update Member.";
                return View(model);
            }

            TempData["Success"] = "Member Updated Successfully.";
            return RedirectToAction(nameof(Index));
        }

        // Get Delete Member View
        [HttpGet]
        public async Task<IActionResult> DeleteMember(int id, CancellationToken cancellationToken)
        {
            var result = await members.GetForDeleteAsync(id, cancellationToken);

            if (!result.IsSuccess || result.Value == null)
            {
                return NotFound();
            }

            ViewBag.MemberId = id;
            return View(result.Value);
        }

        // Post Delete Member View
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
        {
            var result = await members.DeleteAsync(id, cancellationToken);

            if (!result.IsSuccess)
            {
                ModelState.AddModelError(string.Empty, result.Error ?? "Cannot delete member.");
                TempData["Error"] = "Cannot Delete Member.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = "Member Deleted Successfully.";
            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public async Task<IActionResult> Photo(string storageKey, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(storageKey))
                return NotFound();

            var result = await attachmentService.GetAsync(storageKey, cancellationToken);
            if (!result.IsSuccess || result.Value is null)
                return NotFound();

            var ext = Path.GetExtension(storageKey).ToLowerInvariant();
            var contentType = ext switch
            {
                ".png" => "image/png",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".webp" => "image/webp",
                ".avif" => "image/avif",
                _ => "application/octet-stream"
            };

            return File(result.Value, contentType);
        }

        private void LogValidationFailure(string action, int? memberId = null)
        {
            var errors = ModelState.Where(entry => entry.Value?.Errors.Count > 0)
                .Select(entry => $"{entry.Key}: {string.Join("; ", entry.Value!.Errors.Select(error => error.ErrorMessage))}")
                .ToArray();
            logger.LogWarning("Member {Action} validation failed for ID {MemberId}. Fields: {ValidationErrors}", action, memberId, string.Join(" | ", errors));
        }
    }

}


