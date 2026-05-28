using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.DepartmentCategorys;

public class DepartmentCategoryEditorViewModel
{
    public EditorMode Mode { get; init; }

    public DepartmentCategoryResponse? Response { get; init; }
    public CreateDepartmentCategoryRequest? CreateRequest { get; init; }
    public UpdateDepartmentCategoryRequest? UpdateRequest { get; init; }

    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;

    public static DepartmentCategoryEditorViewModel ForView(DepartmentCategoryResponse response) =>
        new() { Mode = EditorMode.View, Response = response };

    public static DepartmentCategoryEditorViewModel ForEdit(DepartmentCategoryResponse response) =>
        new()
        {
            Mode = EditorMode.Edit,
            Response = response,
            UpdateRequest = new UpdateDepartmentCategoryRequest
            {
                Id = response.Id,
                Name = response.Name,
                Description = response.Description,
                Active = response.Active
            }
        };

    public static DepartmentCategoryEditorViewModel ForCreate() =>
        new() { Mode = EditorMode.Create, CreateRequest = new CreateDepartmentCategoryRequest() };
}
