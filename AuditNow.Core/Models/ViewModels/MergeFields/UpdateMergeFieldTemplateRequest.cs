namespace AuditNow.Core.Models.ViewModels.MergeFields;

/// <summary>
/// Command model for updating an existing merge field template
/// </summary>
public record UpdateMergeFieldTemplateRequest
{
    public int MergeFieldTemplateID { get; init; }
    public int MergeFieldID { get; init; }
    public int? TemplateTypeID { get; init; }
    public int? CoverLetterID { get; init; }
    public bool Active { get; init; }
    // LastUpdated, UpdatedBy are set by the system
}
