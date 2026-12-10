using AutoMapper;
using ClosedXML.Excel;
using Gymy.BusinessLogic.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using ProjectGym.BusinessLogic.Attachment;
using ProjectGym.BusinessLogic.Comman;
using ProjectGym.BusinessLogic.ViewModel.Members;
using ProjectGym.DataAccess.Enums;
using ProjectGym.DataAccess.Repositories;
using GymMember = ProjectGym.DataAccess.Entities.Member;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.RegularExpressions;

namespace ProjectGym.BusinessLogic.Servies.Member;

public class MemberImportService(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IAttachmentService attachmentService,
    IDateTimeProvider clock,
    ILogger<MemberImportService> logger) : IMemberImportService
{
    private const int MaxRows = 2000;

    private static readonly string[] RequiredColumns =
    [
        "name", "email", "phone", "dateofbirth", "gender",
        "buildingnumber", "city", "street", "height", "weight", "bloodtype"
    ];

    private static readonly Regex NameRegex = new(@"^[a-zA-Z\s]+$", RegexOptions.Compiled);
    private static readonly Regex PhoneRegex = new(@"^(010|011|012|015)\d{8}$", RegexOptions.Compiled);
    private static readonly EmailAddressAttribute EmailValidator = new();

    public async Task<Result<ImportMembersViewModel>> ImportAsync(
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
            logger.LogWarning(ex, "Member import failed: the uploaded file is not a readable workbook");
            return Result<ImportMembersViewModel>.Failure("The file is not a valid .xlsx workbook.");
        }

        using (workbook)
        {
            var sheet = workbook.Worksheets.FirstOrDefault();
            if (sheet is null)
                return Result<ImportMembersViewModel>.Failure("The workbook has no sheets.");

            var usedRows = sheet.RowsUsed().ToList();
            if (usedRows.Count == 0)
                return Result<ImportMembersViewModel>.Failure("The sheet is empty.");

            var headerRow = usedRows[0];
            var columns = MapColumns(headerRow);
            var photoColumn = columns.TryGetValue("photo", out var photoColumnNumber)
                ? photoColumnNumber
                : (int?)null;

            if (sheet.Pictures.Any() && photoColumn is null)
            {
                return Result<ImportMembersViewModel>.Failure(
                    "Add an optional Photo header and anchor each embedded image in that row's Photo cell.");
            }

            var missing = RequiredColumns.Where(c => !columns.ContainsKey(c)).ToList();
            if (missing.Count > 0)
            {
                return Result<ImportMembersViewModel>.Failure(
                    "Missing columns: " + string.Join(", ", missing) +
                    ". The first row must contain the column headers.");
            }

            if (usedRows.Count - 1 > MaxRows)
            {
                return Result<ImportMembersViewModel>.Failure(
                    $"The file has more than {MaxRows} rows. Split it and import in parts.");
            }

            var existing = await unitOfWork.Members.GetAllAsync(cancellationToken);
            var takenEmails = existing.Select(m => m.Email).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var takenPhones = existing.Select(m => m.Phone).ToHashSet();

            var rows = new List<MemberImportRow>();
            var toInsert = new List<(MemberImportRow Row, GymMember Member)>();
            var savedPhotoKeys = new List<string>();

            for (var i = 1; i < usedRows.Count; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var importRow = new MemberImportRow { RowNumber = usedRows[i].RowNumber() };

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
                                var savePhotoResult = await attachmentService.SaveAsync(
                                    formFile, AttachmentCategories.Members, cancellationToken);

                                if (savePhotoResult.IsFailure)
                                    importRow.Errors.Add(savePhotoResult.Error ?? "The photo could not be saved.");
                                else
                                {
                                    photoKey = savePhotoResult.Value;
                                    savedPhotoKeys.Add(photoKey!);
                                }
                            }
                            catch (Exception ex)
                            {
                                logger.LogWarning(ex, "Could not save photo for imported member row {RowNumber}", importRow.RowNumber);
                                importRow.Errors.Add("The photo could not be saved.");
                            }
                        }

                        if (!importRow.HasErrors)
                        {
                            importRow.Photo = photoKey;
                            var member = mapper.Map<GymMember>(importRow);
                            member.JoinDate = clock.Today;

                            takenEmails.Add(member.Email);
                            takenPhones.Add(member.Phone);
                            toInsert.Add((importRow, member));
                        }
                    }
                }

                rows.Add(importRow);
            }

            if (toInsert.Count > 0)
            {
                try
                {
                    foreach (var (_, member) in toInsert)
                        await unitOfWork.Members.AddAsync(member, cancellationToken);

                    await unitOfWork.CommitAsync(cancellationToken);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Member import failed while saving {Count} members", toInsert.Count);
                    foreach (var photoKey in savedPhotoKeys)
                    {
                        try
                        {
                            await attachmentService.DeleteAsync(photoKey, cancellationToken);
                        }
                        catch (Exception cleanupException)
                        {
                            logger.LogWarning(cleanupException, "Could not remove imported member photo {PhotoKey}", photoKey);
                        }
                    }

                    return Result<ImportMembersViewModel>.Failure(
                        "The members could not be saved. Nothing was imported.");
                }

                foreach (var (row, _) in toInsert)
                    row.IsImported = true;
            }

            logger.LogInformation(
                "Member import finished: {Imported} imported, {Failed} rejected",
                rows.Count(r => r.IsImported),
                rows.Count(r => !r.IsImported));

            var result = new ImportMembersViewModel
            {
                Rows = rows,
                TotalRows = rows.Count,
                ImportedCount = rows.Count(r => r.IsImported),
                FailedCount = rows.Count(r => !r.IsImported)
            };

            return Result<ImportMembersViewModel>.Success(result);
        }
    }

    private bool ValidateRow(
        IXLRow row,
        IReadOnlyDictionary<string, int> columns,
        MemberImportRow importRow,
        HashSet<string> takenEmails,
        HashSet<string> takenPhones)
    {
        var name = GetText(row, columns, "name");
        var email = GetText(row, columns, "email").ToLowerInvariant();
        var phone = GetText(row, columns, "phone");
        var city = GetText(row, columns, "city");
        var street = GetText(row, columns, "street");
        var notes = GetText(row, columns, "notes");

        importRow.Name = name;
        importRow.Email = email;
        importRow.Phone = phone;
        importRow.City = city;
        importRow.Street = street;
        importRow.Notes = notes;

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

        if (string.IsNullOrWhiteSpace(city))
            importRow.Errors.Add("City is required.");

        if (string.IsNullOrWhiteSpace(street))
            importRow.Errors.Add("Street is required.");

        if (!TryGetDecimal(GetCell(row, columns, "height"), out var height) || height is <= 0 or > 300)
            importRow.Errors.Add("Height must be between 1 and 300.");
        else
            importRow.Height = height;

        if (!TryGetDecimal(GetCell(row, columns, "weight"), out var weight) || weight is <= 0 or > 500)
            importRow.Errors.Add("Weight must be between 1 and 500.");
        else
            importRow.Weight = weight;

        if (!TryParseBloodType(GetText(row, columns, "bloodtype"), out var bloodType))
            importRow.Errors.Add("Blood type must be like A+, O-, AB-.");
        else
            importRow.BloodType = bloodType;

        return importRow.Errors.Count == 0;
    }

    private static Dictionary<string, int> MapColumns(IXLRow headerRow)
    {
        var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        foreach (var cell in headerRow.CellsUsed())
        {
            var key = Normalize(cell.GetString());
            if (key.Length == 0)
                continue;

            map[key] = cell.Address.ColumnNumber;
        }

        return map;
    }

    private static string Normalize(string text)
        => new(text.Where(char.IsLetterOrDigit).ToArray());

    private static IXLCell GetCell(IXLRow row, IReadOnlyDictionary<string, int> columns, string key)
        => row.Cell(columns[key]);

    private static string GetText(IXLRow row, IReadOnlyDictionary<string, int> columns, string key)
        => columns.TryGetValue(key, out var column)
            ? row.Cell(column).GetString().Trim()
            : string.Empty;

    private static bool TryGetDecimal(IXLCell cell, out decimal value)
    {
        if (cell.DataType == XLDataType.Number)
        {
            value = (decimal)cell.GetDouble();
            return true;
        }

        return decimal.TryParse(cell.GetString().Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out value);
    }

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
        var value = text.Trim().ToLowerInvariant();

        switch (value)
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

    private static bool TryParseBloodType(string text, out BloodType bloodType)
    {
        var value = text.Trim().ToUpperInvariant()
            .Replace(" ", string.Empty)
            .Replace("POSITIVE", "+")
            .Replace("NEGATIVE", "-")
            .Replace("+VE", "+")
            .Replace("-VE", "-");

        var map = new Dictionary<string, BloodType>
        {
            ["A+"] = BloodType.APositive,
            ["A-"] = BloodType.ANegative,
            ["B+"] = BloodType.BPositive,
            ["B-"] = BloodType.BNegative,
            ["AB+"] = BloodType.ABPositive,
            ["AB-"] = BloodType.ABNegative,
            ["O+"] = BloodType.OPositive,
            ["O-"] = BloodType.ONegative
        };

        if (map.TryGetValue(value, out bloodType))
            return true;

        return Enum.TryParse(value, true, out bloodType) && Enum.IsDefined(bloodType);
    }
}
