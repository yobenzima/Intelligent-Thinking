using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.Handhelds;

/// <summary>
/// Wrapper ViewModel for the handheld editor partial view
/// </summary>
public class HandheldEditorViewModel
{
    public EditorMode Mode { get; init; }
    
    // For View and Edit modes
    public HandheldResponse? Response { get; init; }
    
    // For Create mode
    public CreateHandheldRequest? CreateRequest { get; init; }
    
    // For Edit mode
    public UpdateHandheldRequest? UpdateRequest { get; init; }
    
    // Convenience properties
    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;
    
    public int HandheldID => Response?.HandheldID ?? UpdateRequest?.HandheldID ?? 0;
    public string HandheldName => Response?.HandheldName ?? UpdateRequest?.HandheldName ?? CreateRequest?.HandheldName ?? string.Empty;
    public string? SQLUser => Response?.SQLUser ?? UpdateRequest?.SQLUser ?? CreateRequest?.SQLUser;
    public string? SQLPassword => Response?.SQLPassword ?? UpdateRequest?.SQLPassword ?? CreateRequest?.SQLPassword;
    public byte[]? ConfigFile => Response?.ConfigFile ?? UpdateRequest?.ConfigFile ?? CreateRequest?.ConfigFile;
    public DateTime? ConfigTimestamp => Response?.ConfigTimestamp ?? UpdateRequest?.ConfigTimestamp ?? CreateRequest?.ConfigTimestamp;
    public bool Active => Response?.Active ?? UpdateRequest?.Active ?? true;
    public DateTime? LastUpdated => Response?.LastUpdated;
    public string? UpdatedBy => Response?.UpdatedBy;
    
    // Factory methods for clean instantiation
    public static HandheldEditorViewModel ForView(HandheldResponse response) =>
        new() { Mode = EditorMode.View, Response = response };
    
    public static HandheldEditorViewModel ForEdit(HandheldResponse response) =>
        new() 
        { 
            Mode = EditorMode.Edit, 
            Response = response,
            UpdateRequest = new UpdateHandheldRequest
            {
                HandheldID = response.HandheldID,
                HandheldName = response.HandheldName,
                SQLUser = response.SQLUser,
                SQLPassword = response.SQLPassword,
                ConfigFile = response.ConfigFile,
                ConfigTimestamp = response.ConfigTimestamp,
                Active = response.Active
            }
        };
    
    public static HandheldEditorViewModel ForCreate() =>
        new() 
        { 
            Mode = EditorMode.Create,
            CreateRequest = new CreateHandheldRequest()
        };
}
