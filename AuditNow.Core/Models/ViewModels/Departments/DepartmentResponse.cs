namespace AuditNow.Core.Models.ViewModels.Departments;

/// <summary>
/// Read model for displaying department data
/// </summary>
public record DepartmentResponse
{
    public int DepartmentID { get; init; }
    public int? ParentDepartmentID { get; init; }
    public string DepartmentName { get; init; } = string.Empty;
    public int SiteID { get; init; }
    public string? Comments { get; init; }
    public string UpdatedBy { get; init; } = string.Empty;
    public DateTime LastUpdated { get; init; }
    public bool Active { get; init; }
}
