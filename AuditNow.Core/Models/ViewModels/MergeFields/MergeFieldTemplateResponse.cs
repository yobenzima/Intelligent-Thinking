namespace AuditNow.Core.Models.ViewModels.MergeFields;

/// <summary>
/// Read model for displaying merge field template data
/// </summary>
public record MergeFieldTemplateResponse
{
    public int MergeFieldTemplateID { get; init; }
    public int MergeFieldID { get; init; }
    public int? TemplateTypeID { get; init; }
    public int? CoverLetterID { get; init; }
    public DateTime? LastUpdated { get; init; }
    public string? UpdatedBy { get; init; }
    public bool Active { get; init; }
}
