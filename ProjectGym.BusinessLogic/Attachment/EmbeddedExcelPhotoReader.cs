using ClosedXML.Excel;
using ClosedXML.Excel.Drawings;

namespace ProjectGym.BusinessLogic.Attachment;

public sealed record EmbeddedExcelPhoto(byte[] Bytes, string FileName, string ContentType);

public static class EmbeddedExcelPhotoReader
{
    public static EmbeddedExcelPhoto? Read(
        IXLWorksheet worksheet,
        int rowNumber,
        int photoColumn,
        out string? error)
    {
        error = null;
        var picture = worksheet.Pictures.FirstOrDefault(p =>
            p.TopLeftCell.Address.RowNumber == rowNumber &&
            p.TopLeftCell.Address.ColumnNumber == photoColumn);

        if (picture is null)
            return null;

        var (extension, contentType) = picture.Format switch
        {
            XLPictureFormat.Png => (".png", "image/png"),
            XLPictureFormat.Jpeg => (".jpg", "image/jpeg"),
            XLPictureFormat.Webp => (".webp", "image/webp"),
            _ => (string.Empty, string.Empty)
        };

        if (extension.Length == 0)
        {
            error = "Photo must be a PNG, JPEG or WEBP image.";
            return null;
        }

        var imageStream = picture.ImageStream;
        if (imageStream.Length == 0)
        {
            error = "The embedded photo is empty.";
            return null;
        }

        if (imageStream.Length > AttachmentRules.MaxBytes)
        {
            error = $"The embedded photo exceeds {AttachmentRules.MaxBytes / (1024 * 1024)} MB.";
            return null;
        }

        var bytes = imageStream.ToArray();
        return new EmbeddedExcelPhoto(bytes, $"photo{extension}", contentType);
    }
}
