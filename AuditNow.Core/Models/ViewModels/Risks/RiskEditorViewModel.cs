using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.Risks;

/// <summary>
/// Wrapper ViewModel for the risk editor partial view
/// </summary>
public class RiskEditorViewModel
{
    public EditorMode Mode { get; init; }
    
    public RiskResponse? Response { get; init; }
    public CreateRiskRequest? CreateRequest { get; init; }
    public UpdateRiskRequest? UpdateRequest { get; init; }
    
    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;
    
    public int RiskID => Response?.RiskID ?? UpdateRequest?.RiskID ?? 0;
    public string RiskName => Response?.RiskName ?? UpdateRequest?.RiskName ?? CreateRequest?.RiskName ?? string.Empty;
    public string? Description => Response?.Description ?? UpdateRequest?.Description ?? CreateRequest?.Description;
    public int RiskPriorityTypeID => Response?.RiskPriorityTypeID ?? UpdateRequest?.RiskPriorityTypeID ?? CreateRequest?.RiskPriorityTypeID ?? 0;
    public int OrderBy => Response?.OrderBy ?? UpdateRequest?.OrderBy ?? CreateRequest?.OrderBy ?? 0;
    public bool Active => Response?.Active ?? UpdateRequest?.Active ?? true;
    public DateTime? LastUpdated => Response?.LastUpdated;
    public string? UpdatedBy => Response?.UpdatedBy;
    
    public static RiskEditorViewModel ForView(RiskResponse response) =>
        new() { Mode = EditorMode.View, Response = response };
    
    public static RiskEditorViewModel ForEdit(RiskResponse response) =>
        new() 
        { 
            Mode = EditorMode.Edit, 
            Response = response,
            UpdateRequest = new UpdateRiskRequest
            {
                RiskID = response.RiskID,
                RiskName = response.RiskName,
                Description = response.Description,
                RiskPriorityTypeID = response.RiskPriorityTypeID,
                OrderBy = response.OrderBy,
                Active = response.Active
            }
        };
    
    public static RiskEditorViewModel ForCreate() =>
        new() { Mode = EditorMode.Create, CreateRequest = new CreateRiskRequest() };
}
