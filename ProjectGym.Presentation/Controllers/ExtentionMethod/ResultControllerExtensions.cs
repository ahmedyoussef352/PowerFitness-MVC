namespace ProjectGym.Presentation.Controllers.ExtentionMethod
{
    using Gymy.BusinessLogic.Common;
    using Microsoft.AspNetCore.Mvc;
    public static class ResultControllerExtensions
    {
        public static IActionResult ViewIndexOrEmpty<T>(
            this Controller controller,
            Result<IReadOnlyList<T>> result,
            string fallbackError)
        {
            if (result.IsFailure)
            {
                controller.TempData["Error"] = result.Error ?? fallbackError;
                return controller.View(Array.Empty<T>());
            }

            return controller.View(result.Value);
        }

        public static IActionResult RedirectIndexOnFailure(
            this Controller controller,
            Result result,
            string fallbackError)
        {
            controller.TempData["Error"] = result.Error ?? fallbackError;
            return controller.RedirectToAction("Index");
        }

        public static IActionResult ViewOrNotFound<T>(
            this Controller controller,
            Result<T> result)
        {
            if (result.IsFailure)
            {
                return controller.NotFound();
            }

            return controller.View(result.Value);
        }

        public static IActionResult ViewDetailsOrRedirect<T>(
            this Controller controller,
            Result<T> result,
            string fallbackError)
        {
            if (result.IsFailure)
            {
                return controller.RedirectIndexOnFailure(result, fallbackError);
            }

            return controller.View(result.Value);
        }

        public static IActionResult ViewFormOnFailure<T>(
            this Controller controller,
            Result result,
            T model,
            string tempDataError)
        {
            controller.AddFailureToModelState(result);
            controller.TempData["Error"] = tempDataError;
            return controller.View(model);
        }

        public static void AddFailureToModelState(
            this Controller controller,
            Result result)
        {
            controller.ModelState.AddModelError(result.Errorkey ?? string.Empty, result.Error!);
        }
    }
}
