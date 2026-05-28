namespace AuditNow.Core.Models.ViewModels.Departments;

/// <summary>
/// Command model for updating an existing department
/// </summary>
public record UpdateDepartmentRequest
{
    public int DepartmentID { get; init; }
    public int? ParentDepartmentID { get; init; }
    public string DepartmentName { get; init; } = string.Empty;
    public int SiteID { get; init; }
    public string? Comments { get; init; }
    public bool Active { get; init; }
    // LastUpdated, UpdatedBy are set by the system
}
