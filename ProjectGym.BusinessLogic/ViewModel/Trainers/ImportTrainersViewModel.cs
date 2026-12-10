using Microsoft.AspNetCore.Http;
using ProjectGym.DataAccess.Enums;

namespace ProjectGym.BusinessLogic.ViewModel.Trainers;

public class ImportTrainersViewModel
{
    public IFormFile? File { get; set; }
    public int TotalRows { get; set; }
    public int ImportedCount { get; set; }
    public int FailedCount { get; set; }
    public IReadOnlyList<TrainerImportRow> Rows { get; set; } = [];
}

public class TrainerImportRow
{
    public int RowNumber { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateOnly? DateOfBirth { get; set; }
    public Gender? Gender { get; set; }
    public int? BuildingNumber { get; set; }
    public string City { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public Speciality? Speciality { get; set; }
    public string? Photo { get; set; }
    public bool IsImported { get; set; }
    public List<string> Errors { get; set; } = [];
    public bool HasErrors => Errors.Count > 0;
}
