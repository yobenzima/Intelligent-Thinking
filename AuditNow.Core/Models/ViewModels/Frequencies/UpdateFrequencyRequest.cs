namespace AuditNow.Core.Models.ViewModels.Frequencies;

/// <summary>
/// Command model for updating an existing frequency
/// </summary>
public record UpdateFrequencyRequest
{
    public int FrequencyID { get; init; }
    public string FrequencyName { get; init; } = string.Empty;
    public int OrderBy { get; init; }
    public bool IsOnceOff { get; init; }
    public bool IsDaily { get; init; }
    public bool IsWeekly { get; init; }
    public bool IsFortnightly { get; init; }
    public bool IsMonthly { get; init; }
    public bool IsBiMonthly { get; init; }
    public bool IsQuarterly { get; init; }
    public bool IsSixMonthly { get; init; }
    public bool IsAnnual { get; init; }
    public bool IsAdhoc { get; init; }
    public bool IsShift { get; init; }
    // LastUpdated, UpdatedBy are set by the system
}
