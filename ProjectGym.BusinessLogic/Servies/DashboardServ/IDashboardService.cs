using Gymy.BusinessLogic.Common;
using ProjectGym.BusinessLogic.ViewModel.Home;

namespace ProjectGym.BusinessLogic.Servies.Dashboard
{
    public interface IDashboardService
    {
        Task<Result<HomeDashboardViewModel>> GetHomePageStatistics(CancellationToken cancellationToken = default);
    }
}
