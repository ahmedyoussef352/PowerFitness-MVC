using Gymy.BusinessLogic.Common;
using ProjectGym.BusinessLogic.ViewModel.MemberShip;

namespace ProjectGym.BusinessLogic.Servies.MemberShipServ
{
    public interface IMemberShipService
    {
        public Task<Result<IReadOnlyList<IndexMemberShipViewModel>>> GetAllAsync(CancellationToken cancellationToken = default);
    }
}
