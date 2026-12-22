using Gymy.BusinessLogic.Common;
using ProjectGym.BusinessLogic.ViewModel.MemberShip;

namespace ProjectGym.BusinessLogic.Servies.MemberShipServ
{
    public interface IMemberShipService
    {
        public Task<Result<IReadOnlyList<IndexMemberShipViewModel>>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<MembershipLookupViewModel>>> GetMembersAsync(CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<MembershipLookupViewModel>>> GetPlansAsync(CancellationToken cancellationToken = default);
        Task<Result> CreateAsync(CreateMemberShipViewModel model, CancellationToken cancellationToken = default);
        Task<Result> CancelAsync(int id, CancellationToken cancellationToken = default);
    }
}
