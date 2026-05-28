namespace AuditNow.Core.Models.ViewModels.Departments;

/// <summary>
/// Command model for creating a new department
/// </summary>
public record CreateDepartmentRequest
{
    public int? ParentDepartmentID { get; init; }
    public string DepartmentName { get; init; } = string.Empty;
    public int SiteID { get; init; }
    public string? Comments { get; init; }
    // Active defaults to true (set in service/controller)
    // DepartmentID, LastUpdated, UpdatedBy are set by the system
}
