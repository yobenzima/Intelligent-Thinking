namespace AuditNow.Core.Models.ViewModels.DistributionLists;

/// <summary>
/// Command model for creating a new distribution list
/// </summary>
public record CreateDistributionListRequest
{
    public string DistributionListName { get; init; } = string.Empty;
    public string? Description { get; init; }
    public DateTime? LastUpdated { get; init; }
    public string? UpdatedBy { get; init; }
    // Active defaults to true (set in service/controller)
}
