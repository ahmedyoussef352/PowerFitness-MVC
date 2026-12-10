using Gymy.BusinessLogic.Common;
using ProjectGym.BusinessLogic.ViewModel.Trainers;

namespace ProjectGym.BusinessLogic.Servies.TrainerServ;

public interface ITrainerImportService
{
    Task<Result<ImportTrainersViewModel>> ImportAsync(
        Stream excelStream,
        CancellationToken cancellationToken = default);
}
