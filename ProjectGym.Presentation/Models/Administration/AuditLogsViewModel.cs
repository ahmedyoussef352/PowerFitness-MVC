namespace ProjectGym.Presentation.Models.Administration;

public sealed class AuditLogsViewModel
{
    public IReadOnlyList<AuditLogEntryViewModel> Entries { get; init; } = [];
    public string? Search { get; init; }
    public string? Level { get; init; }
    public int TotalCount { get; init; }
}

public sealed class AuditLogEntryViewModel
{
    public DateTimeOffset Timestamp { get; init; }
    public string Level { get; init; } = "INF";
    public string LevelLabel { get; init; } = "Information";
    public string Category { get; init; } = "System";
    public string Summary { get; init; } = string.Empty;
    public string Details { get; init; } = string.Empty;
}
