namespace AuditNow.Core.Models.ViewModels.MergeFields;

/// <summary>
/// Command model for creating a new merge field
/// </summary>
public record CreateMergeFieldRequest
{
    public string? MergeFieldName { get; init; } 
    public string? Table { get; init; }
    public string? Field { get; init; }
    public string? Query { get; init; }
    public DateTime LastUpdated { get; init; }
}
