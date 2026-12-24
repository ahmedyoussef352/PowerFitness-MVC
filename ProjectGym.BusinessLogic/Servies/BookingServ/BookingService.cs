using Gymy.BusinessLogic.Common;
using Microsoft.Extensions.Logging;
using ProjectGym.BusinessLogic.Comman;
using ProjectGym.BusinessLogic.Realtime;
using ProjectGym.BusinessLogic.ViewModel.Booking;
using ProjectGym.BusinessLogic.ViewModel.MemberShip;
using ProjectGym.DataAccess.Entities;
using ProjectGym.DataAccess.Repositories;

namespace ProjectGym.BusinessLogic.Servies.BookingServ;

public interface IBookingService
{
    Task<Result<IReadOnlyList<SessionScheduleViewModel>>> GetScheduleAsync(CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<MemberForSessionViewModel>>> GetMembersAsync(int sessionId, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<MembershipLookupViewModel>>> GetEligibleMembersAsync(int sessionId, CancellationToken cancellationToken = default);
    Task<Result> CreateAsync(CreateBookingViewModel model, CancellationToken cancellationToken = default);
    Task<Result> CancelAsync(int sessionId, int memberId, CancellationToken cancellationToken = default);
    Task<Result> MarkAttendedAsync(int sessionId, int memberId, CancellationToken cancellationToken = default);
}

public sealed class BookingService(IUnitOfWork unitOfWork, IDateTimeProvider clock, ILogger<BookingService> logger, IGymRealtimeNotifier realtimeNotifier) : IBookingService
{
    public async Task<Result<IReadOnlyList<SessionScheduleViewModel>>> GetScheduleAsync(CancellationToken cancellationToken = default)
    {
        var now = clock.UtcNow.ToLocalTime();
        var sessions = await unitOfWork.Sessions.GetAllAsync(cancellationToken, s => s.Category, s => s.Trainer, s => s.Bookings);
        var rows = sessions.Where(s => s.EndTime >= now).OrderBy(s => s.StartTime).Select(s => new SessionScheduleViewModel
        {
            Id = s.Id, CategoryName = s.Category.Name, Description = s.Description, TrainerName = s.Trainer.Name,
            StartTime = s.StartTime, EndTime = s.EndTime, Capacity = s.Capacity,
            BookedCount = s.Bookings.Count(b => !b.IsDeleted), Status = s.StartTime > now ? "Upcoming" : "Ongoing"
        }).ToList();
        return Result<IReadOnlyList<SessionScheduleViewModel>>.Success(rows);
    }

    public async Task<Result<IReadOnlyList<MemberForSessionViewModel>>> GetMembersAsync(int sessionId, CancellationToken cancellationToken = default)
    {
        if (await unitOfWork.Sessions.GetByIdAsync(sessionId, cancellationToken) is null)
            return Result<IReadOnlyList<MemberForSessionViewModel>>.Failure("Session not found.");
        var bookings = await unitOfWork.Bookings.GetAllAsync(cancellationToken, b => b.Member);
        var rows = bookings.Where(b => b.SessionId == sessionId).OrderBy(b => b.Member.Name).Select(b => new MemberForSessionViewModel
        { SessionId = b.SessionId, MemberId = b.MemberId, MemberName = b.Member.Name, BookingDate = b.Date, IsAttended = b.IsAttended }).ToList();
        return Result<IReadOnlyList<MemberForSessionViewModel>>.Success(rows);
    }

    public async Task<Result<IReadOnlyList<MembershipLookupViewModel>>> GetEligibleMembersAsync(int sessionId, CancellationToken cancellationToken = default)
    {
        if (await unitOfWork.Sessions.GetByIdAsync(sessionId, cancellationToken) is null)
            return Result<IReadOnlyList<MembershipLookupViewModel>>.Failure("Session not found.");
        var memberships = await unitOfWork.MemberShips.GetAllAsync(cancellationToken, m => m.Member);
        var booked = await unitOfWork.Bookings.FindAsync(b => b.SessionId == sessionId, cancellationToken);
        var bookedIds = booked.Select(b => b.MemberId).ToHashSet();
        var members = memberships.Where(m => m.StartDate <= clock.Today && m.EndDate >= clock.Today && !bookedIds.Contains(m.MemberId))
            .Select(m => m.Member).DistinctBy(m => m.Id).OrderBy(m => m.Name)
            .Select(m => new MembershipLookupViewModel { Id = m.Id, Name = m.Name }).ToList();
        return Result<IReadOnlyList<MembershipLookupViewModel>>.Success(members);
    }

    public async Task<Result> CreateAsync(CreateBookingViewModel model, CancellationToken cancellationToken = default)
    {
        var session = await unitOfWork.Sessions.GetDetailsByIdAsync(model.SessionId, true, cancellationToken, s => s.Bookings);
        if (session is null) { logger.LogWarning("Booking creation failed: session {SessionId} was not found", model.SessionId); return Result.Failure("Session not found."); }
        if (session.StartTime <= clock.UtcNow.ToLocalTime()) { logger.LogWarning("Booking creation failed: session {SessionId} has already started", model.SessionId); return Result.Failure("Bookings can only be added before a session starts."); }
        if (session.Bookings.Count(b => !b.IsDeleted) >= session.Capacity) { logger.LogWarning("Booking creation failed: session {SessionId} is full", model.SessionId); return Result.Failure("Session is full."); }
        if (!await unitOfWork.MemberShips.ExistAsync(m => m.MemberId == model.MemberId && m.StartDate <= clock.Today && m.EndDate >= clock.Today, cancellationToken))
        { logger.LogWarning("Booking creation failed: member {MemberId} has no active membership", model.MemberId); return Result.Failure("Member does not have an active membership."); }
        if (await unitOfWork.Bookings.ExistAsync(b => b.SessionId == model.SessionId && b.MemberId == model.MemberId, cancellationToken))
        { logger.LogWarning("Booking creation failed: member {MemberId} already booked session {SessionId}", model.MemberId, model.SessionId); return Result.Failure("Member is already booked for this session."); }
        await unitOfWork.Bookings.AddAsync(new Booking { SessionId = session.Id, MemberId = model.MemberId, Date = DateOnly.FromDateTime(session.StartTime) }, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);
        await realtimeNotifier.ScheduleChangedAsync(cancellationToken);
        await realtimeNotifier.DashboardChangedAsync(cancellationToken);
        logger.LogInformation("Member {MemberId} booked session {SessionId}", model.MemberId, model.SessionId);
        return Result.Success();
    }

    public async Task<Result> CancelAsync(int sessionId, int memberId, CancellationToken cancellationToken = default)
    {
        var booking = (await unitOfWork.Bookings.FindAsync(b => b.SessionId == sessionId && b.MemberId == memberId, cancellationToken)).FirstOrDefault();
        if (booking is null) { logger.LogWarning("Booking cancellation failed: member {MemberId} has no booking for session {SessionId}", memberId, sessionId); return Result.Failure("Booking not found."); }
        var session = await unitOfWork.Sessions.GetByIdAsync(sessionId, cancellationToken);
        if (session is null || session.StartTime <= clock.UtcNow.ToLocalTime()) { logger.LogWarning("Booking cancellation failed: session {SessionId} has started or was not found", sessionId); return Result.Failure("A booking cannot be cancelled after the session starts."); }
        await unitOfWork.Bookings.SoftDeleteAsync(booking, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);
        await realtimeNotifier.ScheduleChangedAsync(cancellationToken);
        await realtimeNotifier.DashboardChangedAsync(cancellationToken);
        logger.LogInformation("Booking cancelled for member {MemberId}, session {SessionId}", memberId, sessionId);
        return Result.Success();
    }

    public async Task<Result> MarkAttendedAsync(int sessionId, int memberId, CancellationToken cancellationToken = default)
    {
        var booking = (await unitOfWork.Bookings.FindAsync(b => b.SessionId == sessionId && b.MemberId == memberId, cancellationToken)).FirstOrDefault();
        if (booking is null) { logger.LogWarning("Attendance update failed: member {MemberId} has no booking for session {SessionId}", memberId, sessionId); return Result.Failure("Booking not found."); }
        var session = await unitOfWork.Sessions.GetByIdAsync(sessionId, cancellationToken);
        var now = clock.UtcNow.ToLocalTime();
        if (session is null || session.StartTime > now || session.EndTime < now) { logger.LogWarning("Attendance update failed: session {SessionId} is not ongoing", sessionId); return Result.Failure("Attendance can only be marked while the session is ongoing."); }
        if (!booking.IsAttended) { booking.IsAttended = true; unitOfWork.Bookings.Update(booking); await unitOfWork.CommitAsync(cancellationToken); }
        await realtimeNotifier.ScheduleChangedAsync(cancellationToken);
        await realtimeNotifier.DashboardChangedAsync(cancellationToken);
        logger.LogInformation("Member {MemberId} marked attended for session {SessionId}", memberId, sessionId);
        return Result.Success();
    }
}
