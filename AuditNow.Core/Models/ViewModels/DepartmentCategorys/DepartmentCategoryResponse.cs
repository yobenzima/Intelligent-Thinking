namespace AuditNow.Core.Models.ViewModels.DepartmentCategorys;

public class DepartmentCategoryResponse
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public bool Active { get; set; }
    public System.DateTime? LastUpdated { get; set; }
    public string? UpdatedBy { get; set; }
}
