namespace ProjectGym.BusinessLogic.Attachment
{
    public class AttachmentRules
    {
        public const long MaxBytes = 5 * 1024 * 1024; // 5MB

        public static readonly HashSet<string> AllowedExtensions =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
            ".jpg",
            ".jpeg",
            ".png",
            ".avif",
            ".webp"
            };
    }
}
