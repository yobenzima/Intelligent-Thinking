namespace AuditNow.Core.Models.ViewModels.DepartmentCategorys;

public record CreateDepartmentCategoryRequest
{
    public string? Name { get; init; }
    public string? Description { get; init; }
    public bool Active { get; init; } = true;
}
