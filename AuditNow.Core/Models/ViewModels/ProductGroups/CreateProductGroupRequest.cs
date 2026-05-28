namespace AuditNow.Core.Models.ViewModels.ProductGroups;

/// <summary>
/// Command model for creating a new product group
/// </summary>
public record CreateProductGroupRequest
{
    public string ProductGroupName { get; init; } = string.Empty;
    public string? Description { get; init; }
    // Active defaults to true (set in service/controller)
    // ProductGroupID, LastUpdated, UpdatedBy are set by the system
}
