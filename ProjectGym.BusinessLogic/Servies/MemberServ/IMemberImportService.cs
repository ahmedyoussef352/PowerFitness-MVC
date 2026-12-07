using Gymy.BusinessLogic.Common;
using ProjectGym.BusinessLogic.ViewModel.Members;

namespace ProjectGym.BusinessLogic.Servies.Member;

public interface IMemberImportService
{
    Task<Result<ImportMembersViewModel>> ImportAsync(
        Stream excelStream,
        CancellationToken cancellationToken = default);
}
