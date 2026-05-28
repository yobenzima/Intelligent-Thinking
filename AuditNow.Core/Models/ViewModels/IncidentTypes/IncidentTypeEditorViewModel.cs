using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.IncidentTypes;

/// <summary>
/// Wrapper ViewModel for the incident type editor partial view
/// </summary>
public class IncidentTypeEditorViewModel
{
    public EditorMode Mode { get; init; }
    
    public IncidentTypeResponse? Response { get; init; }
    public CreateIncidentTypeRequest? CreateRequest { get; init; }
    public UpdateIncidentTypeRequest? UpdateRequest { get; init; }
    
    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;
    
    public int IncidentTypeID => Response?.IncidentTypeID ?? UpdateRequest?.IncidentTypeID ?? 0;
    public string IncidentTypeName => Response?.IncidentTypeName ?? UpdateRequest?.IncidentTypeName ?? CreateRequest?.IncidentTypeName ?? string.Empty;
    public string? Description => Response?.Description ?? UpdateRequest?.Description ?? CreateRequest?.Description;
    public bool ManageNowIncidentSource => Response?.ManageNowIncidentSource ?? UpdateRequest?.ManageNowIncidentSource ?? CreateRequest?.ManageNowIncidentSource ?? false;
    public bool Active => Response?.Active ?? UpdateRequest?.Active ?? true;
    public DateTime? LastUpdated => Response?.LastUpdated;
    public string? UpdatedBy => Response?.UpdatedBy;
    
    public static IncidentTypeEditorViewModel ForView(IncidentTypeResponse response) =>
        new() { Mode = EditorMode.View, Response = response };
    
    public static IncidentTypeEditorViewModel ForEdit(IncidentTypeResponse response) =>
        new() 
        { 
            Mode = EditorMode.Edit, 
            Response = response,
            UpdateRequest = new UpdateIncidentTypeRequest
            {
                IncidentTypeID = response.IncidentTypeID,
                IncidentTypeName = response.IncidentTypeName,
                Description = response.Description,
                ManageNowIncidentSource = response.ManageNowIncidentSource,
                Active = response.Active
            }
        };
    
    public static IncidentTypeEditorViewModel ForCreate() =>
        new() { Mode = EditorMode.Create, CreateRequest = new CreateIncidentTypeRequest() };
}
