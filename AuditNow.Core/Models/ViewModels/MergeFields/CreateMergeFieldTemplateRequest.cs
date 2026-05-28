namespace AuditNow.Core.Models.ViewModels.MergeFields;

/// <summary>
/// Command model for creating a new merge field template
/// </summary>
public record CreateMergeFieldTemplateRequest
{
    public int MergeFieldID { get; init; }
    public int? TemplateTypeID { get; init; }
    public int? CoverLetterID { get; init; }
    // Active defaults to true (set in service/controller)
    // MergeFieldTemplateID, LastUpdated, UpdatedBy are set by the system
}
