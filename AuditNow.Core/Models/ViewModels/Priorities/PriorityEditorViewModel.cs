using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.Priorities;

/// <summary>
/// Wrapper ViewModel for the priority editor partial view
/// </summary>
public class PriorityEditorViewModel
{
    public EditorMode Mode { get; init; }
    
    public PriorityResponse? Response { get; init; }
    public CreatePriorityRequest? CreateRequest { get; init; }
    public UpdatePriorityRequest? UpdateRequest { get; init; }
    
    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;
    
    public int PriorityID => Response?.PriorityID ?? UpdateRequest?.PriorityID ?? 0;
    public string PriorityName => Response?.PriorityName ?? UpdateRequest?.PriorityName ?? CreateRequest?.PriorityName ?? string.Empty;
    public string? Description => Response?.Description ?? UpdateRequest?.Description ?? CreateRequest?.Description;
    public long TimeToEscalate => Response?.TimeToEscalate ?? UpdateRequest?.TimeToEscalate ?? CreateRequest?.TimeToEscalate ?? 0;
    public int RiskPriorityTypeID => Response?.RiskPriorityTypeID ?? UpdateRequest?.RiskPriorityTypeID ?? CreateRequest?.RiskPriorityTypeID ?? 0;
    public int OrderBy => Response?.OrderBy ?? UpdateRequest?.OrderBy ?? CreateRequest?.OrderBy ?? 0;
    public bool Active => Response?.Active ?? UpdateRequest?.Active ?? true;
    public DateTime? LastUpdated => Response?.LastUpdated;
    public string? UpdatedBy => Response?.UpdatedBy;
    
    public static PriorityEditorViewModel ForView(PriorityResponse response) =>
        new() { Mode = EditorMode.View, Response = response };
    
    public static PriorityEditorViewModel ForEdit(PriorityResponse response) =>
        new() 
        { 
            Mode = EditorMode.Edit, 
            Response = response,
            UpdateRequest = new UpdatePriorityRequest
            {
                PriorityID = response.PriorityID,
                PriorityName = response.PriorityName,
                Description = response.Description,
                TimeToEscalate = response.TimeToEscalate,
                RiskPriorityTypeID = response.RiskPriorityTypeID,
                OrderBy = response.OrderBy,
                Active = response.Active
            }
        };
    
    public static PriorityEditorViewModel ForCreate() =>
        new() { Mode = EditorMode.Create, CreateRequest = new CreatePriorityRequest() };
}
