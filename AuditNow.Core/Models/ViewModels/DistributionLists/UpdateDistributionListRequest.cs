namespace AuditNow.Core.Models.ViewModels.DistributionLists;

/// <summary>
/// Command model for updating an existing distribution list
/// </summary>
public record UpdateDistributionListRequest
{
    public int DistributionListID { get; init; }
    public string DistributionListName { get; init; } = string.Empty;
    public string? Description { get; init; }
    public DateTime? LastUpdated { get; init; }
    public string? UpdatedBy { get; init; }
    public bool Active { get; init; }
}
