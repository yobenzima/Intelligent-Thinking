using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.UserRoles;

public class UserRoleEditorViewModel
{
    public EditorMode Mode { get; init; }

    public UserRoleResponse? Response { get; init; }
    public CreateUserRoleRequest? CreateRequest { get; init; }
    public UpdateUserRoleRequest? UpdateRequest { get; init; }

    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;

    public static UserRoleEditorViewModel ForView(UserRoleResponse response) =>
        new() { Mode = EditorMode.View, Response = response };

    public static UserRoleEditorViewModel ForEdit(UserRoleResponse response) =>
        new()
        {
            Mode = EditorMode.Edit,
            Response = response,
            UpdateRequest = new UpdateUserRoleRequest
            {
                Id = response.Id,
                Name = response.Name,
                Description = response.Description,
                Active = response.Active
            }
        };

    public static UserRoleEditorViewModel ForCreate() =>
        new() { Mode = EditorMode.Create, CreateRequest = new CreateUserRoleRequest() };
}
