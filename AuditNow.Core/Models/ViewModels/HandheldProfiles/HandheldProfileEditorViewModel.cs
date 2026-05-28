using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.HandheldProfiles;

/// <summary>
/// Wrapper ViewModel for the handheld profile editor partial view
/// </summary>
public class HandheldProfileEditorViewModel
{
    public EditorMode Mode { get; init; }
    
    // For View and Edit modes
    public HandheldProfileResponse? Response { get; init; }
    
    // For Create mode
    public CreateHandheldProfileRequest? CreateRequest { get; init; }
    
    // For Edit mode
    public UpdateHandheldProfileRequest? UpdateRequest { get; init; }
    
    // Convenience properties
    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;
    
    public int HandheldProfileID => Response?.HandheldProfileID ?? UpdateRequest?.HandheldProfileID ?? 0;
    public string HandheldProfileName => Response?.HandheldProfileName ?? UpdateRequest?.HandheldProfileName ?? CreateRequest?.HandheldProfileName ?? string.Empty;
    public string? Description => Response?.Description ?? UpdateRequest?.Description ?? CreateRequest?.Description;
    public bool Active => Response?.Active ?? UpdateRequest?.Active ?? true;
    public DateTime? LastUpdated => Response?.LastUpdated;
    public string? UpdatedBy => Response?.UpdatedBy;
    public Guid? ReplID => Response?.ReplID;
    
    // Factory methods for clean instantiation
    public static HandheldProfileEditorViewModel ForView(HandheldProfileResponse response) =>
        new() { Mode = EditorMode.View, Response = response };
    
    public static HandheldProfileEditorViewModel ForEdit(HandheldProfileResponse response) =>
        new() 
        { 
            Mode = EditorMode.Edit, 
            Response = response,
            UpdateRequest = new UpdateHandheldProfileRequest
            {
                HandheldProfileID = response.HandheldProfileID,
                HandheldProfileName = response.HandheldProfileName,
                Description = response.Description,
                Active = response.Active
            }
        };
    
    public static HandheldProfileEditorViewModel ForCreate() =>
        new() 
        { 
            Mode = EditorMode.Create,
            CreateRequest = new CreateHandheldProfileRequest()
        };
}