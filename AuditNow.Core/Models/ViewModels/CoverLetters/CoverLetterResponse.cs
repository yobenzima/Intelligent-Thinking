namespace AuditNow.Core.Models.ViewModels.CoverLetters;

/// <summary>
/// Read model for displaying cover letter data
/// </summary>
public record CoverLetterResponse
{
    public int CoverLetterID { get; init; }
    public string CoverLetterName { get; init; } = string.Empty;
    public string CoverLetterText { get; init; } = string.Empty;
    public string UpdatedBy { get; init; } = string.Empty;
    public DateTime LastUpdated { get; init; }
    public bool Active { get; init; }
}
