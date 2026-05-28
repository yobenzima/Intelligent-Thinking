using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.UserProfiles;

/// <summary>
/// Wrapper ViewModel for the user profile editor partial view
/// </summary>
public class UserProfileEditViewModel
{
    public EditorMode Mode { get; init; }

    public UserProfileResponse? Response { get; init; }
    public CreateUserProfileRequest? CreateRequest { get; init; }
    public UpdateUserProfileRequest? UpdateRequest { get; init; }

    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;

    public int UserProfileID => Response?.UserProfileID
        ?? UpdateRequest?.UserProfileID
        ?? 0;

    public string UserProfileName => Response?.UserProfile
        ?? UpdateRequest?.UserProfile
        ?? CreateRequest?.UserProfile
        ?? string.Empty;

    public string Description => Response?.Description
        ?? UpdateRequest?.Description
        ?? CreateRequest?.Description
        ?? string.Empty;

    public bool Active => Response?.Active
        ?? UpdateRequest?.Active
        ?? CreateRequest?.Active
        ?? true;

    public DateTime LastUpdated => Response?.LastUpdated
        ?? UpdateRequest?.LastUpdated
        ?? CreateRequest?.LastUpdated
        ?? default;

    public string UpdatedBy => Response?.UpdatedBy
        ?? UpdateRequest?.UpdatedBy
        ?? CreateRequest?.UpdatedBy
        ?? string.Empty;

    public static UserProfileEditViewModel ForView(UserProfileResponse response) =>
        new() { Mode = EditorMode.View, Response = response };

    public static UserProfileEditViewModel ForEdit(UserProfileResponse response) =>
        new()
        {
            Mode = EditorMode.Edit,
            Response = response,
            UpdateRequest = new UpdateUserProfileRequest
            {
                UserProfileID = response.UserProfileID,
                UserProfile = response.UserProfile,
                Description = response.Description,
                LastUpdated = response.LastUpdated,
                UpdatedBy = response.UpdatedBy,
                Active = response.Active
            }
        };

    public static UserProfileEditViewModel ForCreate() =>
        new()
        {
            Mode = EditorMode.Create,
            CreateRequest = new CreateUserProfileRequest()
        };
}
