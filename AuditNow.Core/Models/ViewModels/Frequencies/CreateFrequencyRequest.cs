namespace AuditNow.Core.Models.ViewModels.Frequencies;

/// <summary>
/// Command model for creating a new frequency
/// </summary>
public record CreateFrequencyRequest
{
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
    // FrequencyID, LastUpdated, UpdatedBy are set by the system
}
