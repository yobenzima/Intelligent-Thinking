using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.AuditGroup;

/// <summary>
/// Wrapper ViewModel for the editor partial view
/// </summary>
public class AuditGroupEditorViewModel
{
    public EditorMode Mode { get; init; }
    
    // For View and Edit modes
    public AuditGroupResponse? Response { get; init; }
    
    // For Create mode
    public CreateAuditGroupRequest? CreateRequest { get; init; }
    
    // For Edit mode
    public UpdateAuditGroupRequest? UpdateRequest { get; init; }
    
    // Convenience properties
    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;
    
    public int AuditGroupID => Response?.AuditGroupID ?? UpdateRequest?.AuditGroupID ?? 0;
    public string AuditGroupName => Response?.AuditGroupName ?? UpdateRequest?.AuditGroupName ?? CreateRequest?.AuditGroupName ?? string.Empty;
    public string? Comments => Response?.Comments ?? UpdateRequest?.Comments ?? CreateRequest?.Comments;
    public bool Active => Response?.Active ?? UpdateRequest?.Active ?? true;
    public DateTime? LastUpdated => Response?.LastUpdated;
    public string? UpdatedBy => Response?.UpdatedBy;
    
    // Factory methods for clean instantiation
    public static AuditGroupEditorViewModel ForView(AuditGroupResponse response) =>
        new() { Mode = EditorMode.View, Response = response };
    
    public static AuditGroupEditorViewModel ForEdit(AuditGroupResponse response) =>
        new() 
        { 
            Mode = EditorMode.Edit, 
            Response = response,
            UpdateRequest = new UpdateAuditGroupRequest
            {
                AuditGroupID = response.AuditGroupID,
                AuditGroupName = response.AuditGroupName,
                Comments = response.Comments,
                Active = response.Active
            }
        };
    
    public static AuditGroupEditorViewModel ForCreate() =>
        new() 
        { 
            Mode = EditorMode.Create,
            CreateRequest = new CreateAuditGroupRequest()
        };
}