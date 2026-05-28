using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.UserProfiles;

public class UserProfileEditorViewModel
{
    public EditorMode Mode { get; init; }

    public UserProfileResponse? Response { get; init; }
    public CreateUserProfileRequest? CreateRequest { get; init; }
    public UpdateUserProfileRequest? UpdateRequest { get; init; }

    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;

    public static UserProfileEditorViewModel ForView(UserProfileResponse response) =>
        new() { Mode = EditorMode.View, Response = response };

    public static UserProfileEditorViewModel ForEdit(UserProfileResponse response) =>
        new()
        {
            Mode = EditorMode.Edit,
            Response = response,
            UpdateRequest = new UpdateUserProfileRequest
            {
                UserProfileID = response.UserProfileID,
                UserProfile = response.UserProfile,
                Description = response.Description,
                Active = response.Active
            }
        };

    public static UserProfileEditorViewModel ForCreate() =>
        new() { Mode = EditorMode.Create, CreateRequest = new CreateUserProfileRequest() };
}
