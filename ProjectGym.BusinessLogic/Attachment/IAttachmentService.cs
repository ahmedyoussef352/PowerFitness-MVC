using Gymy.BusinessLogic.Common;
using Microsoft.AspNetCore.Http;

namespace ProjectGym.BusinessLogic.Attachment
{
    public interface IAttachmentService
    {
        Task<Result<string>> SaveAsync(IFormFile file, string category,
        CancellationToken ct = default);

        Task<Result<Stream>> GetAsync(string storageKey, CancellationToken ct = default);

        Task<Result> DeleteAsync(string storageKey, CancellationToken ct = default);
    }
}
