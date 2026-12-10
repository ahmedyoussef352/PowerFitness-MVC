using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.RegularExpressions;
using AutoMapper;
using ClosedXML.Excel;
using Gymy.BusinessLogic.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using ProjectGym.BusinessLogic.Attachment;
using ProjectGym.BusinessLogic.Comman;
using ProjectGym.BusinessLogic.ViewModel.Trainers;
using ProjectGym.DataAccess.Enums;
using ProjectGym.DataAccess.Repositories;
using GymTrainer = ProjectGym.DataAccess.Entities.Trainer;

namespace ProjectGym.BusinessLogic.Servies.TrainerServ;

public class TrainerImportService(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IAttachmentService attachmentService,
    IDateTimeProvider clock,
    ILogger<TrainerImportService> logger) : ITrainerImportService
{
    private const int MaxRows = 2000;
    private static readonly string[] RequiredColumns =
    [
        "name", "email", "phone", "dateofbirth", "gender",
        "buildingnumber", "city", "street", "speciality"
    ];
    private static readonly Regex NameRegex = new(@"^[a-zA-Z\s]+$", RegexOptions.Compiled);
    private static readonly Regex PhoneRegex = new(@"^(010|011|012|015)\d{8}$", RegexOptions.Compiled);
    private static readonly EmailAddressAttribute EmailValidator = new();

    public async Task<Result<ImportTrainersViewModel>> ImportAsync(
        Stream excelStream,
        CancellationToken cancellationToken = default)
    {
        XLWorkbook workbook;
        try
        {
            workbook = new XLWorkbook(excelStream);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Trainer import failed: the uploaded file is not a readable workbook");
            return Result<ImportTrainersViewModel>.Failure("The file is not a valid .xlsx workbook.");
        }

        using (workbook)
        {
            var sheet = workbook.Worksheets.FirstOrDefault();
            if (sheet is null)
                return Result<ImportTrainersViewModel>.Failure("The workbook has no sheets.");

            var usedRows = sheet.RowsUsed().ToList();
            if (usedRows.Count == 0)
                return Result<ImportTrainersViewModel>.Failure("The sheet is empty.");

            var columns = MapColumns(usedRows[0]);
            var photoColumn = columns.TryGetValue("photo", out var photoColumnNumber)
                ? photoColumnNumber
                : (int?)null;

            if (sheet.Pictures.Any() && photoColumn is null)
            {
                return Result<ImportTrainersViewModel>.Failure(
                    "Add an optional Photo header and anchor each embedded image in that row's Photo cell.");
            }

            var missing = RequiredColumns.Where(column => !columns.ContainsKey(column)).ToList();
            if (missing.Count > 0)
            {
                return Result<ImportTrainersViewModel>.Failure(
                    "Missing columns: " + string.Join(", ", missing) +
                    ". The first row must contain the column headers.");
            }

            if (usedRows.Count - 1 > MaxRows)
                return Result<ImportTrainersViewModel>.Failure(
                    $"The file has more than {MaxRows} rows. Split it and import in parts.");

            var existing = await unitOfWork.Trainers.GetAllAsync(cancellationToken);
            var takenEmails = existing.Select(trainer => trainer.Email)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            var takenPhones = existing.Select(trainer => trainer.Phone).ToHashSet();

            var rows = new List<TrainerImportRow>();
            var toInsert = new List<(TrainerImportRow Row, GymTrainer Trainer)>();
            var savedPhotoKeys = new List<string>();

            for (var i = 1; i < usedRows.Count; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var importRow = new TrainerImportRow { RowNumber = usedRows[i].RowNumber() };

                if (ValidateRow(usedRows[i], columns, importRow, takenEmails, takenPhones))
                {
                    string? photoError = null;
                    var photo = photoColumn.HasValue
                        ? EmbeddedExcelPhotoReader.Read(sheet, importRow.RowNumber, photoColumn.Value, out photoError)
                        : null;

                    if (photoError is not null)
                    {
                        importRow.Errors.Add(photoError);
                    }
                    else
                    {
                        string? photoKey = null;
                        if (photo is not null)
                        {
                            try
                            {
                                await using var photoStream = new MemoryStream(photo.Bytes);
                                var formFile = new FormFile(photoStream, 0, photoStream.Length, "Photo", photo.FileName)
                                {
                                    Headers = new HeaderDictionary(),
                                    ContentType = photo.ContentType
                                };
                                var saveResult = await attachmentService.SaveAsync(
                                    formFile, AttachmentCategories.Trainers, cancellationToken);

                                if (saveResult.IsFailure)
                                    importRow.Errors.Add(saveResult.Error ?? "The photo could not be saved.");
                                else
                                {
                                    photoKey = saveResult.Value;
                                    savedPhotoKeys.Add(photoKey!);
                                }
                            }
                            catch (Exception ex)
                            {
                                logger.LogWarning(ex, "Could not save photo for imported trainer row {RowNumber}", importRow.RowNumber);
                                importRow.Errors.Add("The photo could not be saved.");
                            }
                        }

                        if (!importRow.HasErrors)
                        {
                            importRow.Photo = photoKey;
                            var trainer = mapper.Map<GymTrainer>(importRow);
                            trainer.HireDate = clock.Today;

                            takenEmails.Add(trainer.Email);
                            takenPhones.Add(trainer.Phone);
                            toInsert.Add((importRow, trainer));
                        }
                    }
                }

                rows.Add(importRow);
            }

            if (toInsert.Count > 0)
            {
                try
                {
                    foreach (var (_, trainer) in toInsert)
                        await unitOfWork.Trainers.AddAsync(trainer, cancellationToken);

                    await unitOfWork.CommitAsync(cancellationToken);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Trainer import failed while saving {Count} trainers", toInsert.Count);
                    foreach (var photoKey in savedPhotoKeys)
                    {
                        try
                        {
                            await attachmentService.DeleteAsync(photoKey, cancellationToken);
                        }
                        catch (Exception cleanupException)
                        {
                            logger.LogWarning(cleanupException, "Could not remove imported trainer photo {PhotoKey}", photoKey);
                        }
                    }

                    return Result<ImportTrainersViewModel>.Failure(
                        "The trainers could not be saved. Nothing was imported.");
                }

                foreach (var (row, _) in toInsert)
                    row.IsImported = true;
            }

            var result = new ImportTrainersViewModel
            {
                Rows = rows,
                TotalRows = rows.Count,
                ImportedCount = rows.Count(row => row.IsImported),
                FailedCount = rows.Count(row => !row.IsImported)
            };

            logger.LogInformation(
                "Trainer import finished: {Imported} imported, {Failed} rejected",
                result.ImportedCount,
                result.FailedCount);

            return Result<ImportTrainersViewModel>.Success(result);
        }
    }

    private bool ValidateRow(
        IXLRow row,
        IReadOnlyDictionary<string, int> columns,
        TrainerImportRow importRow,
        HashSet<string> takenEmails,
        HashSet<string> takenPhones)
    {
        var name = GetText(row, columns, "name");
        var email = GetText(row, columns, "email").ToLowerInvariant();
        var phone = GetText(row, columns, "phone");
        importRow.Name = name;
        importRow.Email = email;
        importRow.Phone = phone;
        importRow.City = GetText(row, columns, "city");
        importRow.Street = GetText(row, columns, "street");

        if (string.IsNullOrWhiteSpace(name))
            importRow.Errors.Add("Name is required.");
        else if (!NameRegex.IsMatch(name))
            importRow.Errors.Add("Name can only contain letters and spaces.");

        if (string.IsNullOrWhiteSpace(email))
            importRow.Errors.Add("Email is required.");
        else if (!EmailValidator.IsValid(email))
            importRow.Errors.Add("Email is not valid.");
        else if (takenEmails.Contains(email))
            importRow.Errors.Add("This email already exists.");

        if (string.IsNullOrWhiteSpace(phone))
            importRow.Errors.Add("Phone is required.");
        else if (!PhoneRegex.IsMatch(phone))
            importRow.Errors.Add("Phone must be 11 digits starting with 010, 011, 012 or 015.");
        else if (takenPhones.Contains(phone))
            importRow.Errors.Add("This phone number already exists.");

        if (!TryParseDate(GetCell(row, columns, "dateofbirth"), out var dateOfBirth))
            importRow.Errors.Add("Date of birth is not a valid date (use dd/MM/yyyy).");
        else if (dateOfBirth >= clock.Today)
            importRow.Errors.Add("Date of birth must be in the past.");
        else
            importRow.DateOfBirth = dateOfBirth;

        if (!TryParseGender(GetText(row, columns, "gender"), out var gender))
            importRow.Errors.Add("Gender must be Male or Female.");
        else
            importRow.Gender = gender;

        if (!int.TryParse(GetText(row, columns, "buildingnumber"), out var buildingNumber)
            || buildingNumber is < 1 or > 9000)
            importRow.Errors.Add("Building number must be between 1 and 9000.");
        else
            importRow.BuildingNumber = buildingNumber;

        if (string.IsNullOrWhiteSpace(importRow.City))
            importRow.Errors.Add("City is required.");
        if (string.IsNullOrWhiteSpace(importRow.Street))
            importRow.Errors.Add("Street is required.");

        if (!TryParseSpeciality(GetText(row, columns, "speciality"), out var speciality))
            importRow.Errors.Add("Speciality must be one of: Cardio, Flexibility, Balance, Endurance, Strength or Yoga.");
        else
            importRow.Speciality = speciality;

        return !importRow.HasErrors;
    }

    private static Dictionary<string, int> MapColumns(IXLRow headerRow)
    {
        var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (var cell in headerRow.CellsUsed())
        {
            var key = Normalize(cell.GetString());
            if (key is "specialty" or "specialties")
                key = "speciality";
            if (key.Length > 0)
                map[key] = cell.Address.ColumnNumber;
        }

        return map;
    }

    private static string Normalize(string value)
        => new string(value.Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant();

    private static IXLCell GetCell(IXLRow row, IReadOnlyDictionary<string, int> columns, string key)
        => row.Cell(columns[key]);

    private static string GetText(IXLRow row, IReadOnlyDictionary<string, int> columns, string key)
        => columns.TryGetValue(key, out var column) ? row.Cell(column).GetString().Trim() : string.Empty;

    private static bool TryParseDate(IXLCell cell, out DateOnly date)
    {
        if (cell.DataType == XLDataType.DateTime)
        {
            date = DateOnly.FromDateTime(cell.GetDateTime());
            return true;
        }

        string[] formats = ["dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "d-M-yyyy", "yyyy-MM-dd", "MM/dd/yyyy"];
        if (DateTime.TryParseExact(cell.GetString().Trim(), formats,
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
        {
            date = DateOnly.FromDateTime(parsed);
            return true;
        }

        date = default;
        return false;
    }

    private static bool TryParseGender(string text, out Gender gender)
    {
        switch (text.Trim().ToLowerInvariant())
        {
            case "male":
            case "m":
            case "1":
            case "ذكر":
                gender = Gender.Male;
                return true;
            case "female":
            case "f":
            case "2":
            case "أنثى":
            case "انثى":
                gender = Gender.Female;
                return true;
            default:
                gender = default;
                return false;
        }
    }

    private static bool TryParseSpeciality(string text, out Speciality speciality)
        => Enum.TryParse(text.Trim(), true, out speciality) && Enum.IsDefined(speciality);
}
