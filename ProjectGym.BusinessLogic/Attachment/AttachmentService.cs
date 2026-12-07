using Gymy.BusinessLogic.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;

namespace ProjectGym.BusinessLogic.Attachment
{
    public class AttachmentService(IHostEnvironment hostEnvironment) : IAttachmentService
    {
        private readonly string _root = Path.Combine(hostEnvironment.ContentRootPath, "Attachments");

        public async Task<Result<string>> SaveAsync(IFormFile file, string category, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(category))
                return Result<string>.Failure("Invalid category");

            var validation = await ValidateImageAsync(file, ct);
            if (validation.IsFailure)
                return Result<string>.Failure(validation.Error ?? "Image is not valid");

            var ext = NormalizedExtension(Path.GetExtension(file.FileName));
            var fileName = $"{Guid.NewGuid():N}{ext}";

            var safeCategory = Path.GetFileName(category);
            var dir = Path.Combine(_root, safeCategory);
            Directory.CreateDirectory(dir);

            var fullPath = Path.Combine(dir, fileName);
            await using var stream = new FileStream(fullPath, FileMode.CreateNew);
            await file.CopyToAsync(stream, ct);

            return Result<string>.Success($"{safeCategory}/{fileName}");
        }

        private static string NormalizedExtension(string v)
    => string.Equals(v, ".jpeg", StringComparison.OrdinalIgnoreCase)
        ? ".jpg"
        : v.ToLowerInvariant();

        private static async Task<Result> ValidateImageAsync(IFormFile file, CancellationToken cancellationToken)
        {
            if (file is null || file.Length == 0)
                return Result.Failure("No file uploaded");

            if (file.Length > AttachmentRules.MaxBytes)
                return Result.Failure("File size exceeded");

            var ext = Path.GetExtension(file.FileName);
            if (string.IsNullOrWhiteSpace(ext) || !AttachmentRules.AllowedExtensions.Contains(ext))
                return Result.Failure("File extension is not allowed");

            await Task.CompletedTask;
            return Result.Success();
        }

        public Task<Result> DeleteAsync(string storageKey, CancellationToken ct = default)
        {
            var fullPath = ToFullPath(storageKey);

            if (!File.Exists(fullPath))
                return Task.FromResult(Result.Failure("File does not exist"));

            File.Delete(fullPath);
            return Task.FromResult(Result.Success());
        }

        public Task<Result<Stream>> GetAsync(string storageKey, CancellationToken ct = default)
        {
            var fullPath = ToFullPath(storageKey);

            if (!File.Exists(fullPath))
                return Task.FromResult(Result<Stream>.Failure("File does not exist"));

            Stream stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);
            return Task.FromResult(Result<Stream>.Success(stream));
        }

        public string ToFullPath(string storageKey)
            => Path.Combine(_root, storageKey.Replace('/', Path.DirectorySeparatorChar));
    }
}
