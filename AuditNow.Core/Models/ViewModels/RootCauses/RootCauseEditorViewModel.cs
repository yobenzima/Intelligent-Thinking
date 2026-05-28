using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.RootCauses;

/// <summary>
/// Wrapper ViewModel for the root cause editor partial view
/// </summary>
public class RootCauseEditorViewModel
{
    public EditorMode Mode { get; init; }
    
    public RootCauseResponse? Response { get; init; }
    public CreateRootCauseRequest? CreateRequest { get; init; }
    public UpdateRootCauseRequest? UpdateRequest { get; init; }
    
    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;
    
    public int RootCauseID => Response?.RootCauseID ?? UpdateRequest?.RootCauseID ?? 0;
    public string RootCauseName => Response?.RootCauseName ?? UpdateRequest?.RootCauseName ?? CreateRequest?.RootCauseName ?? string.Empty;
    public string? Description => Response?.Description ?? UpdateRequest?.Description ?? CreateRequest?.Description;
    public bool Active => Response?.Active ?? UpdateRequest?.Active ?? true;
    public DateTime? LastUpdated => Response?.LastUpdated;
    public string? UpdatedBy => Response?.UpdatedBy;
    
    public static RootCauseEditorViewModel ForView(RootCauseResponse response) =>
        new() { Mode = EditorMode.View, Response = response };
    
    public static RootCauseEditorViewModel ForEdit(RootCauseResponse response) =>
        new() 
        { 
            Mode = EditorMode.Edit, 
            Response = response,
            UpdateRequest = new UpdateRootCauseRequest
            {
                RootCauseID = response.RootCauseID,
                RootCauseName = response.RootCauseName,
                Description = response.Description,
                Active = response.Active
            }
        };
    
    public static RootCauseEditorViewModel ForCreate() =>
        new() { Mode = EditorMode.Create, CreateRequest = new CreateRootCauseRequest() };
}
