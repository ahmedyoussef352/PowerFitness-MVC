using Gymy.BusinessLogic.Common;
using ProjectGym.BusinessLogic.Comman;
using ProjectGym.BusinessLogic.ViewModel.MemberShip;
using ProjectGym.DataAccess.Repositories;

namespace ProjectGym.BusinessLogic.Servies.MemberShipServ;

public class MemberShipService(IUnitOfWork unitOfWork,
IDateTimeProvider clock) : IMemberShipService
{
    public async Task<Result<IReadOnlyList<IndexMemberShipViewModel>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var memberships = await unitOfWork.MemberShips.GetAllAsync(cancellationToken
            //includes: [m => m.Plan && m.Member]
            );


        var membershipList = memberships.Select(m => new IndexMemberShipViewModel
        {
            Id = m.Id,
            MemberId = m.Member.Id,
            MemberName = m.Member.Name,
            PlanName = m.Plan.Name,
            StartDate = m.StartDate.ToDateTime(TimeOnly.MinValue),
            EndDate = m.EndDate.ToDateTime(TimeOnly.MinValue),
        }).ToList();

        return Result<IReadOnlyList<IndexMemberShipViewModel>>.Success(membershipList);
    }
}
