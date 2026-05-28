using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.IncidentTitles;

/// <summary>
/// Wrapper ViewModel for the incident title editor partial view
/// </summary>
public class IncidentTitleEditorViewModel
{
    public EditorMode Mode { get; init; }
    
    public IncidentTitleResponse? Response { get; init; }
    public CreateIncidentTitleRequest? CreateRequest { get; init; }
    public UpdateIncidentTitleRequest? UpdateRequest { get; init; }
    
    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;
    
    public int IncidentTitleID => Response?.IncidentTitleID ?? UpdateRequest?.IncidentTitleID ?? 0;
    public string IncidentTitleName => Response?.IncidentTitleName ?? UpdateRequest?.IncidentTitleName ?? CreateRequest?.IncidentTitleName ?? string.Empty;
    public string? Description => Response?.Description ?? UpdateRequest?.Description ?? CreateRequest?.Description;
    public bool? IsOther => Response?.IsOther ?? UpdateRequest?.IsOther ?? CreateRequest?.IsOther;
    public bool? IsiThNkActionIncident => Response?.IsiThNkActionIncident ?? UpdateRequest?.IsiThNkActionIncident ?? CreateRequest?.IsiThNkActionIncident;
    public bool Active => Response?.Active ?? UpdateRequest?.Active ?? true;
    public DateTime? LastUpdated => Response?.LastUpdated;
    public string? UpdatedBy => Response?.UpdatedBy;
    
    public static IncidentTitleEditorViewModel ForView(IncidentTitleResponse response) =>
        new() { Mode = EditorMode.View, Response = response };
    
    public static IncidentTitleEditorViewModel ForEdit(IncidentTitleResponse response) =>
        new() 
        { 
            Mode = EditorMode.Edit, 
            Response = response,
            UpdateRequest = new UpdateIncidentTitleRequest
            {
                IncidentTitleID = response.IncidentTitleID,
                IncidentTitleName = response.IncidentTitleName,
                Description = response.Description,
                IsOther = response.IsOther,
                IsiThNkActionIncident = response.IsiThNkActionIncident,
                Active = response.Active
            }
        };
    
    public static IncidentTitleEditorViewModel ForCreate() =>
        new() { Mode = EditorMode.Create, CreateRequest = new CreateIncidentTitleRequest() };
}
