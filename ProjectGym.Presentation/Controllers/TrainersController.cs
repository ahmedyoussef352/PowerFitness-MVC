using Gymy.BusinessLogic.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ProjectGym.BusinessLogic.Attachment;
using ProjectGym.BusinessLogic.Servies.TrainerServ;
using ProjectGym.BusinessLogic.ViewModel.Members;
using ProjectGym.BusinessLogic.ViewModel.Trainers;

namespace ProjectGym.Presentation.Controllers;

[Authorize]
public class TrainersController(
    ITrainerService trainers,
    ITrainerImportService trainerImportService,
    IAttachmentService attachmentService,
    ILogger<TrainersController> logger) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await trainers.GetAllAsync(cancellationToken);

        if (!result.IsSuccess)
        {
            TempData["Error"] = result.Error ?? "Cannot load trainers.";
            return View(new List<TrainerIndexViewModel>());
        }

        return View(result.Value);
    }

    [HttpGet]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public IActionResult Import() => View(new ImportTrainersViewModel());

    [HttpPost]
    [Authorize(Roles = "Admin,SuperAdmin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Import(ImportTrainersViewModel model, CancellationToken cancellationToken)
    {
        if (model.File is null || model.File.Length == 0)
        {
            logger.LogWarning("Trainer import validation failed: no Excel file was uploaded");
            ModelState.AddModelError(string.Empty, "Choose an Excel file first.");
            return View(new ImportTrainersViewModel());
        }

        var extension = Path.GetExtension(model.File.FileName).ToLowerInvariant();
        if (extension is not (".xlsx" or ".xlsm"))
        {
            logger.LogWarning("Trainer import validation failed: unsupported file extension {Extension}", extension);
            ModelState.AddModelError(string.Empty, "Only .xlsx files are allowed.");
            return View(new ImportTrainersViewModel());
        }

        await using var stream = model.File.OpenReadStream();
        var result = await trainerImportService.ImportAsync(stream, cancellationToken);

        if (!result.IsSuccess || result.Value is null)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "The import failed.");
            TempData["Error"] = "Cannot Import Trainers.";
            return View(new ImportTrainersViewModel());
        }

        TempData["Success"] = result.Value.ImportedCount > 0
            ? $"Imported {result.Value.ImportedCount} trainers, {result.Value.FailedCount} rejected."
            : "Nothing was imported, check the errors below.";

        return View(result.Value);
    }

    [HttpGet]
    public async Task<IActionResult> Photo(string storageKey, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(storageKey))
            return NotFound();

        var result = await attachmentService.GetAsync(storageKey, cancellationToken);
        if (!result.IsSuccess || result.Value is null)
            return NotFound();

        var contentType = Path.GetExtension(storageKey).ToLowerInvariant() switch
        {
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".webp" => "image/webp",
            ".avif" => "image/avif",
            _ => "application/octet-stream"
        };

        return File(result.Value, contentType);
    }

    [HttpGet]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public IActionResult Create() => View();

    [HttpPost]
    [Authorize(Roles = "Admin,SuperAdmin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateTrainerViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            LogValidationFailure("Create");
            return View(model);
        }

        Result result = await trainers.CreateAsync(model, cancellationToken);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Cannot create trainer.");
            TempData["Error"] = "Cannot Create Trainer.";
            return View(model);
        }

        TempData["Success"] = "Trainer Created Successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var result = await trainers.GetDetailsByIdAsync(id, cancellationToken);
        if (!result.IsSuccess || result.Value is null)
            return NotFound();

        return View(result.Value);
    }

    [HttpGet]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var result = await trainers.GetForUpdateAsync(id, cancellationToken);
        if (!result.IsSuccess || result.Value is null)
            return NotFound();

        return View(result.Value);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,SuperAdmin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromRoute] int id, EditTrainerViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            LogValidationFailure("Edit", id);
            return View(model);
        }

        var result = await trainers.UpdateAsync(id, model, cancellationToken);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Cannot update trainer.");
            TempData["Error"] = result.Error ?? "Cannot Update Trainer.";
            return View(model);
        }

        TempData["Success"] = "Trainer Updated Successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await trainers.GetForDeleteAsync(id, cancellationToken);
        if (!result.IsSuccess || result.Value is null)
            return NotFound();

        ViewBag.TrainerId = id;
        return View(result.Value);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,SuperAdmin")]
    [ValidateAntiForgeryToken]
    [ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        var result = await trainers.DeleteAsync(id, cancellationToken);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Cannot delete trainer.");
            TempData["Error"] = "Can not Delete Trainer Because he has a Session.";
            return RedirectToAction(nameof(Index));
        }

        TempData["Success"] = "Trainer Deleted Successfully.";
        return RedirectToAction(nameof(Index));
    }

    private void LogValidationFailure(string action, int? trainerId = null)
    {
        var errors = ModelState.Where(entry => entry.Value?.Errors.Count > 0)
            .Select(entry => $"{entry.Key}: {string.Join("; ", entry.Value!.Errors.Select(error => error.ErrorMessage))}")
            .ToArray();
        logger.LogWarning("Trainer {Action} validation failed for ID {TrainerId}. Fields: {ValidationErrors}", action, trainerId, string.Join(" | ", errors));
    }
}


