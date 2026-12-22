using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProjectGym.BusinessLogic.Servies.BookingServ;
using ProjectGym.BusinessLogic.ViewModel.Booking;

namespace ProjectGym.Presentation.Controllers;

[Authorize(Roles = "Admin,SuperAdmin")]
public class BookingController(IBookingService bookings) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await bookings.GetScheduleAsync(cancellationToken);
        if (result.IsFailure) TempData["Error"] = result.Error ?? "Could not load session schedule.";
        return View("~/Views/SessionSchedule/Index.cshtml", result.Value ?? []);
    }

    [HttpGet]
    public async Task<IActionResult> GetMembersForUpcomingSession(int id, CancellationToken cancellationToken)
        => await MembersViewAsync(id, false, cancellationToken);

    [HttpGet]
    public async Task<IActionResult> GetMembersForOngoingSessions(int id, CancellationToken cancellationToken)
        => await MembersViewAsync(id, true, cancellationToken);

    [HttpGet]
    public async Task<IActionResult> Create(int id, CancellationToken cancellationToken)
    {
        var members = await bookings.GetEligibleMembersAsync(id, cancellationToken);
        if (members.IsFailure)
        {
            TempData["Error"] = members.Error;
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Members = new SelectList(members.Value, "Id", "Name");
        return View("~/Views/SessionSchedule/Create.cshtml", new CreateBookingViewModel { SessionId = id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateBookingViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            var members = await bookings.GetEligibleMembersAsync(model.SessionId, cancellationToken);
            ViewBag.Members = new SelectList(members.Value ?? [], "Id", "Name", model.MemberId);
            return View("~/Views/SessionSchedule/Create.cshtml", model);
        }
        var result = await bookings.CreateAsync(model, cancellationToken);
        TempData[result.IsSuccess ? "Success" : "Error"] = result.IsSuccess ? "Booking created successfully." : result.Error;
        return RedirectToAction(nameof(GetMembersForUpcomingSession), new { id = model.SessionId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int sessionId, int memberId, CancellationToken cancellationToken)
    {
        var result = await bookings.CancelAsync(sessionId, memberId, cancellationToken);
        TempData[result.IsSuccess ? "Success" : "Error"] = result.IsSuccess ? "Booking cancelled." : result.Error;
        return RedirectToAction(nameof(GetMembersForUpcomingSession), new { id = sessionId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Attended(int sessionId, int memberId, CancellationToken cancellationToken)
    {
        var result = await bookings.MarkAttendedAsync(sessionId, memberId, cancellationToken);
        TempData[result.IsSuccess ? "Success" : "Error"] = result.IsSuccess ? "Attendance updated." : result.Error;
        return RedirectToAction(nameof(GetMembersForOngoingSessions), new { id = sessionId });
    }

    private async Task<IActionResult> MembersViewAsync(int id, bool ongoing, CancellationToken cancellationToken)
    {
        var result = await bookings.GetMembersAsync(id, cancellationToken);
        if (result.IsFailure)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction(nameof(Index));
        }
        ViewData["SessionId"] = id;
        return View(ongoing ? "~/Views/SessionSchedule/GetMembersForOngoingSessions.cshtml" : "~/Views/SessionSchedule/GetMembersForUpcomingSession.cshtml", result.Value);
    }
}


