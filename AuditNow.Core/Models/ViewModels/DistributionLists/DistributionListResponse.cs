namespace AuditNow.Core.Models.ViewModels.DistributionLists;

/// <summary>
/// Read model for displaying distribution list data
/// </summary>
public record DistributionListResponse
{
    public int DistributionListID { get; init; }
    public string DistributionListName { get; init; } = string.Empty;
    public string? Description { get; init; }
    public DateTime LastUpdated { get; init; }
    public string UpdatedBy { get; init; } = string.Empty;
    public bool Active { get; init; }
}
