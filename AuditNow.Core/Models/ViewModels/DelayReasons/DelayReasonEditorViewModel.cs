using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.DelayReasons;

/// <summary>
/// Wrapper ViewModel for the delay reason editor partial view
/// </summary>
public class DelayReasonEditorViewModel
{
    public EditorMode Mode { get; init; }
    
    public DelayReasonResponse? Response { get; init; }
    public CreateDelayReasonRequest? CreateRequest { get; init; }
    public UpdateDelayReasonRequest? UpdateRequest { get; init; }
    
    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;
    
    public int DelayReasonID => Response?.DelayReasonID ?? UpdateRequest?.DelayReasonID ?? 0;
    public string DelayReasonName => Response?.DelayReasonName ?? UpdateRequest?.DelayReasonName ?? CreateRequest?.DelayReasonName ?? string.Empty;
    public string? Description => Response?.Description ?? UpdateRequest?.Description ?? CreateRequest?.Description;
    public bool? IsOther => Response?.IsOther ?? UpdateRequest?.IsOther ?? CreateRequest?.IsOther;
    public bool Active => Response?.Active ?? UpdateRequest?.Active ?? true;
    public DateTime? LastUpdated => Response?.LastUpdated;
    public string? UpdatedBy => Response?.UpdatedBy;
    
    public static DelayReasonEditorViewModel ForView(DelayReasonResponse response) =>
        new() { Mode = EditorMode.View, Response = response };
    
    public static DelayReasonEditorViewModel ForEdit(DelayReasonResponse response) =>
        new() 
        { 
            Mode = EditorMode.Edit, 
            Response = response,
            UpdateRequest = new UpdateDelayReasonRequest
            {
                DelayReasonID = response.DelayReasonID,
                DelayReasonName = response.DelayReasonName,
                Description = response.Description,
                IsOther = response.IsOther,
                Active = response.Active
            }
        };
    
    public static DelayReasonEditorViewModel ForCreate() =>
        new() { Mode = EditorMode.Create, CreateRequest = new CreateDelayReasonRequest() };
}
