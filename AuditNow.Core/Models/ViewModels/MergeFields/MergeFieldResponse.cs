namespace AuditNow.Core.Models.ViewModels.MergeFields;

/// <summary>
/// Read model for displaying merge field data
/// </summary>
public record MergeFieldResponse
{
    public int MergeFieldID { get; init; }
    public string MergeFieldName { get; init; } = string.Empty;
    public string Table { get; init; } = string.Empty;
    public string Field { get; init; } = string.Empty;
    public string? Query { get; init; }
    public DateTime LastUpdated { get; init; }
    public bool Active { get; init; }
}
