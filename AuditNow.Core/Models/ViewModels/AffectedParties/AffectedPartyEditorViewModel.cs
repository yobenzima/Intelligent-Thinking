using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.AffectedParties;

/// <summary>
/// Wrapper ViewModel for the affected party editor partial view
/// </summary>
public class AffectedPartyEditorViewModel
{
    public EditorMode Mode { get; init; }
    
    // For View and Edit modes
    public AffectedPartyResponse? Response { get; init; }
    
    // For Create mode
    public CreateAffectedPartyRequest? CreateRequest { get; init; }
    
    // For Edit mode
    public UpdateAffectedPartyRequest? UpdateRequest { get; init; }
    
    // Convenience properties
    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;
    
    public int AffectedPartyID => Response?.AffectedPartyID ?? UpdateRequest?.AffectedPartyID ?? 0;
    public string AffectedPartyName => Response?.AffectedPartyName ?? UpdateRequest?.AffectedPartyName ?? CreateRequest?.AffectedPartyName ?? string.Empty;
    public string? Comments => Response?.Comments ?? UpdateRequest?.Comments ?? CreateRequest?.Comments;
    public bool Active => Response?.Active ?? UpdateRequest?.Active ?? true;
    public DateTime? LastUpdated => Response?.LastUpdated;
    public string? UpdatedBy => Response?.UpdatedBy;
    
    // Factory methods for clean instantiation
    public static AffectedPartyEditorViewModel ForView(AffectedPartyResponse response) =>
        new() { Mode = EditorMode.View, Response = response };
    
    public static AffectedPartyEditorViewModel ForEdit(AffectedPartyResponse response) =>
        new() 
        { 
            Mode = EditorMode.Edit, 
            Response = response,
            UpdateRequest = new UpdateAffectedPartyRequest
            {
                AffectedPartyID = response.AffectedPartyID,
                AffectedPartyName = response.AffectedPartyName,
                Comments = response.Comments,
                Active = response.Active
            }
        };
    
    public static AffectedPartyEditorViewModel ForCreate() =>
        new() 
        { 
            Mode = EditorMode.Create,
            CreateRequest = new CreateAffectedPartyRequest()
        };
}
