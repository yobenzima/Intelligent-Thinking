using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.Profiles;

/// <summary>
/// Wrapper ViewModel for the profile editor partial view
/// </summary>
public class ProfileEditorViewModel
{
    public EditorMode Mode { get; init; }

    // For View and Edit modes
    public ProfileResponse? Response { get; init; }

    // For Create mode
    public CreateProfileRequest? CreateRequest { get; init; }

    // For Edit mode
    public UpdateProfileRequest? UpdateRequest { get; init; }

    // Convenience properties
    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;

    public int ProfileID => Response?.ProfileID ?? UpdateRequest?.ProfileID ?? 0;
    public string ProfileName => Response?.ProfileName ?? UpdateRequest?.ProfileName ?? CreateRequest?.ProfileName ?? string.Empty;
    public string? ProfileComments => Response?.ProfileComments ?? UpdateRequest?.ProfileComments ?? CreateRequest?.ProfileComments ?? string.Empty;
    public DateTime? ProfileDate => Response?.ProfileDate ?? UpdateRequest?.ProfileDate ?? CreateRequest?.ProfileDate;
    public string? UpdatedBy => Response?.UpdatedBy;

    // Factory methods for clean instantiation
    public static ProfileEditorViewModel ForView(ProfileResponse response) =>
        new() { Mode = EditorMode.View, Response = response };

    public static ProfileEditorViewModel ForEdit(ProfileResponse response) =>
        new()
        {
            Mode = EditorMode.Edit,
            Response = response,
            UpdateRequest = new UpdateProfileRequest
            {
                ProfileID = response.ProfileID,
                ProfileName = response.ProfileName,
                ProfileComments = response.ProfileComments,
                ProfileDate = response.ProfileDate,
                UpdatedBy = response.UpdatedBy,
            }
        };

    public static ProfileEditorViewModel ForCreate() =>
        new()
        {
            Mode = EditorMode.Create,
            CreateRequest = new CreateProfileRequest()
        };
}