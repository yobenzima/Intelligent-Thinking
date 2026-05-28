namespace AuditNow.Core.Models.ViewModels.CoverLetters;

/// <summary>
/// Command model for creating a new cover letter
/// </summary>
public record CreateCoverLetterRequest
{
    public string? CoverLetterName { get; init; }
    public string? CoverLetterText { get; init; }
    public DateTime LastUpdated { get; init; }
    public string? UpdatedBy { get; init; }
}
