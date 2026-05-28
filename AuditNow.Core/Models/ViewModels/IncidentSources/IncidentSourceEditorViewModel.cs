using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.IncidentSources;

/// <summary>
/// Wrapper ViewModel for the incident source editor partial view
/// </summary>
public class IncidentSourceEditorViewModel
{
    public EditorMode Mode { get; init; }
    
    public IncidentSourceResponse? Response { get; init; }
    public CreateIncidentSourceRequest? CreateRequest { get; init; }
    public UpdateIncidentSourceRequest? UpdateRequest { get; init; }
    
    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;
    
    public int IncidentSourceID => Response?.IncidentSourceID ?? UpdateRequest?.IncidentSourceID ?? 0;
    public bool? ManageNowIncidentSource => Response?.ManageNowIncidentSource ?? UpdateRequest?.ManageNowIncidentSource ?? CreateRequest?.ManageNowIncidentSource;
    public string IncidentSourceName => Response?.IncidentSourceName ?? UpdateRequest?.IncidentSourceName ?? CreateRequest?.IncidentSourceName ?? string.Empty;
    public string? Comments => Response?.Comments ?? UpdateRequest?.Comments ?? CreateRequest?.Comments;
    public bool Active => Response?.Active ?? UpdateRequest?.Active ?? true;
    public DateTime? LastUpdated => Response?.LastUpdated;
    public string? UpdatedBy => Response?.UpdatedBy;
    
    public static IncidentSourceEditorViewModel ForView(IncidentSourceResponse response) =>
        new() { Mode = EditorMode.View, Response = response };
    
    public static IncidentSourceEditorViewModel ForEdit(IncidentSourceResponse response) =>
        new() 
        { 
            Mode = EditorMode.Edit, 
            Response = response,
            UpdateRequest = new UpdateIncidentSourceRequest
            {
                IncidentSourceID = response.IncidentSourceID,
                ManageNowIncidentSource = response.ManageNowIncidentSource,
                IncidentSourceName = response.IncidentSourceName,
                Comments = response.Comments,
                Active = response.Active
            }
        };
    
    public static IncidentSourceEditorViewModel ForCreate() =>
        new() { Mode = EditorMode.Create, CreateRequest = new CreateIncidentSourceRequest() };
}
