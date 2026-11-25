using Gymy.BusinessLogic.Common;
using ProjectGym.BusinessLogic.ViewModel.Session;

namespace ProjectGym.BusinessLogic.Servies
{
    public interface ISessionService
    {
        Task<Result<IReadOnlyList<SessionIndexViewModel>>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Result<SessionDetailsViewModel>> GetDetailsById(int Id, CancellationToken cancellationToken = default);

        Task<Result<IReadOnlyList<CategoryLookupItem>>> GetCategoriesAsync(CancellationToken cancellationToken);
        Task<Result<IReadOnlyList<TrainerLookupItem>>> TrainersByCategoryAsync(int categoryId, CancellationToken cancellationToken);

        Task<Result> CreateAsync(SessionCreateVeiwModel model, CancellationToken cancellationToken);
        Task<Result<EditSessionViewModel>> GetForEditById(int Id, CancellationToken cancellationToken = default);
        Task<Result> UpdateAsync(int Id, EditSessionViewModel model, CancellationToken cancellationToken = default);
        Task<Result<DeleteSessionViewModel>> GetForDeleteAsync(int id, CancellationToken cancellationToken);

        Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default);

        //Task<Result<SessionCreateVeiwModel>> CreateSession(CancellationToken cancellationToken);
    }
}
