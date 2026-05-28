namespace AuditNow.Core.Models.ViewModels.ProductGroups;

/// <summary>
/// Command model for updating an existing product group
/// </summary>
public record UpdateProductGroupRequest
{
    public int ProductGroupID { get; init; }
    public string ProductGroupName { get; init; } = string.Empty;
    public string? Description { get; init; }
    public bool Active { get; init; }
    // LastUpdated, UpdatedBy are set by the system
}
