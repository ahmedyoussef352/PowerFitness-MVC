using Gymy.BusinessLogic.Common;
using Microsoft.Extensions.Logging;
using ProjectGym.BusinessLogic.Comman;
using ProjectGym.BusinessLogic.Realtime;
using ProjectGym.BusinessLogic.ViewModel.MemberShip;
using ProjectGym.DataAccess.Entities;
using ProjectGym.DataAccess.Repositories;

namespace ProjectGym.BusinessLogic.Servies.MemberShipServ;

public class MemberShipService(IUnitOfWork unitOfWork, IDateTimeProvider clock, ILogger<MemberShipService> logger, IGymRealtimeNotifier realtimeNotifier) : IMemberShipService
{
    public async Task<Result<IReadOnlyList<IndexMemberShipViewModel>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var rows = await unitOfWork.MemberShips.GetAllAsync(cancellationToken, m => m.Member, m => m.Plan);
        var today = clock.Today;
        var result = rows.Where(m => m.StartDate <= today && m.EndDate >= today).Select(m => new IndexMemberShipViewModel
        {
            Id = m.Id,
            MemberId = m.MemberId,
            MemberName = m.Member.Name,
            PlanName = m.Plan.Name,
            StartDate = m.StartDate.ToDateTime(TimeOnly.MinValue),
            EndDate = m.EndDate.ToDateTime(TimeOnly.MinValue)
        }).OrderByDescending(m => m.StartDate).ToList();
        return Result<IReadOnlyList<IndexMemberShipViewModel>>.Success(result);
    }

    public async Task<Result<IReadOnlyList<MembershipLookupViewModel>>> GetMembersAsync(CancellationToken cancellationToken = default)
    {
        var rows = await unitOfWork.Members.GetAllAsync(cancellationToken);
        return Result<IReadOnlyList<MembershipLookupViewModel>>.Success(rows.OrderBy(m => m.Name).Select(m => new MembershipLookupViewModel { Id = m.Id, Name = m.Name }).ToList());
    }

    public async Task<Result<IReadOnlyList<MembershipLookupViewModel>>> GetPlansAsync(CancellationToken cancellationToken = default)
    {
        var rows = await unitOfWork.Plans.GetAllAsync(cancellationToken);
        return Result<IReadOnlyList<MembershipLookupViewModel>>.Success(rows.Where(p => p.IsActive).OrderBy(p => p.Name).Select(p => new MembershipLookupViewModel { Id = p.Id, Name = p.Name }).ToList());
    }

    public async Task<Result> CreateAsync(CreateMemberShipViewModel model, CancellationToken cancellationToken = default)
    {
        var member = await unitOfWork.Members.GetByIdAsync(model.MemberId, cancellationToken);
        var plan = await unitOfWork.Plans.GetByIdAsync(model.PlanId, cancellationToken);
        if (member is null) { logger.LogWarning("Membership creation failed: member {MemberId} was not found", model.MemberId); return Result.Failure("Member not found."); }
        if (plan is null || !plan.IsActive) { logger.LogWarning("Membership creation failed: plan {PlanId} is missing or inactive", model.PlanId); return Result.Failure("Selected plan is not available."); }
        if (plan.DurationDays <= 0) { logger.LogWarning("Membership creation failed: plan {PlanId} has invalid duration {DurationDays}", plan.Id, plan.DurationDays); return Result.Failure("Plan duration must be greater than zero."); }
        var today = clock.Today;
        if (await unitOfWork.MemberShips.ExistAsync(m => m.MemberId == member.Id && m.StartDate <= today && m.EndDate >= today, cancellationToken))
        {
            logger.LogWarning("Membership creation failed: member {MemberId} already has an active membership", member.Id);
            return Result.Failure("Member already has an active membership.");
        }

        await unitOfWork.MemberShips.AddAsync(new MemberShip { MemberId = member.Id, PlanId = plan.Id, StartDate = today, EndDate = today.AddDays(plan.DurationDays) }, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);
        await realtimeNotifier.DashboardChangedAsync(cancellationToken);
        logger.LogInformation("Membership created for member {MemberId} with plan {PlanId}", member.Id, plan.Id);
        return Result.Success();
    }

    public async Task<Result> CancelAsync(int id, CancellationToken cancellationToken = default)
    {
        var membership = await unitOfWork.MemberShips.GetByIdAsync(id, cancellationToken);
        if (membership is null) { logger.LogWarning("Membership cancellation failed: membership {MembershipId} was not found", id); return Result.Failure("Membership not found."); }
        await unitOfWork.MemberShips.SoftDeleteAsync(membership, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);
        await realtimeNotifier.DashboardChangedAsync(cancellationToken);
        logger.LogInformation("Membership {MembershipId} was cancelled", id);
        return Result.Success();
    }
}
