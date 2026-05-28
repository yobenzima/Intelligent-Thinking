namespace AuditNow.Core.Models.ViewModels.CoverLetters;

/// <summary>
/// Command model for updating an existing cover letter
/// </summary>
public record UpdateCoverLetterRequest
{
    public int CoverLetterID { get; init; }
    public string CoverLetterName { get; init; } = string.Empty;
    public string CoverLetterText { get; init; } = string.Empty;
    public bool Active { get; init; }
    // LastUpdated, UpdatedBy are set by the system
}
