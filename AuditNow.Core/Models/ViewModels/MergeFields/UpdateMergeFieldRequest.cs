namespace AuditNow.Core.Models.ViewModels.MergeFields;

/// <summary>
/// Command model for updating an existing merge field
/// </summary>
public record UpdateMergeFieldRequest
{
    public int MergeFieldID { get; init; }
    public string MergeFieldName { get; init; } = string.Empty;
    public string Table { get; init; } = string.Empty;
    public string Field { get; init; } = string.Empty;
    public string? Query { get; init; }
    public bool Active { get; init; }
    // LastUpdated is set by the system
}
