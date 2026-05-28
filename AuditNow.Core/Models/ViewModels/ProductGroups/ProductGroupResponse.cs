namespace AuditNow.Core.Models.ViewModels.ProductGroups;

/// <summary>
/// Read model for displaying product group data
/// </summary>
public record ProductGroupResponse
{
    public int ProductGroupID { get; init; }
    public string ProductGroupName { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string UpdatedBy { get; init; } = string.Empty;
    public DateTime LastUpdated { get; init; }
    public bool Active { get; init; }
}
