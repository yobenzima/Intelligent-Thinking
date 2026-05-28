using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.Actions;

/// <summary>
/// Wrapper ViewModel for the actions editor partial view
/// </summary>
public class ActionsEditorViewModel
{
    public EditorMode Mode { get; init; }
    
    // For View and Edit modes
    public ActionsResponse? Response { get; init; }
    
    // For Create mode
    public CreateActionsRequest? CreateRequest { get; init; }
    
    // For Edit mode
    public UpdateActionsRequest? UpdateRequest { get; init; }
    
    // Convenience properties
    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;
    
    public int ActionsID => Response?.ActionsID ?? UpdateRequest?.ActionsID ?? 0;
    public string ActionsName => Response?.ActionsName ?? UpdateRequest?.ActionsName ?? CreateRequest?.ActionsName ?? string.Empty;
    public string? Description => Response?.Description ?? UpdateRequest?.Description ?? CreateRequest?.Description;
    public bool IsActionTaken => Response?.IsActionTaken ?? UpdateRequest?.IsActionTaken ?? CreateRequest?.IsActionTaken ?? false;
    public bool IsGlobal => Response?.IsGlobal ?? UpdateRequest?.IsGlobal ?? CreateRequest?.IsGlobal ?? false;
    public bool IsActionReassignment => Response?.IsActionReassignment ?? UpdateRequest?.IsActionReassignment ?? CreateRequest?.IsActionReassignment ?? false;
    public bool IsActionReactivation => Response?.IsActionReactivation ?? UpdateRequest?.IsActionReactivation ?? CreateRequest?.IsActionReactivation ?? false;
    public bool? IsActionEscalation => Response?.IsActionEscalation ?? UpdateRequest?.IsActionEscalation ?? CreateRequest?.IsActionEscalation;
    public bool? IsActionDelayEscalation => Response?.IsActionDelayEscalation ?? UpdateRequest?.IsActionDelayEscalation ?? CreateRequest?.IsActionDelayEscalation;
    public bool IsFeedbackAction => Response?.IsFeedbackAction ?? UpdateRequest?.IsFeedbackAction ?? CreateRequest?.IsFeedbackAction ?? false;
    public bool? IsRootCause => Response?.IsRootCause ?? UpdateRequest?.IsRootCause ?? CreateRequest?.IsRootCause;
    public bool? IsStatusAction => Response?.IsStatusAction ?? UpdateRequest?.IsStatusAction ?? CreateRequest?.IsStatusAction;
    public bool Active => Response?.Active ?? UpdateRequest?.Active ?? true;
    public DateTime? LastUpdated => Response?.LastUpdated;
    public string? UpdatedBy => Response?.UpdatedBy;
    
    // Factory methods for clean instantiation
    public static ActionsEditorViewModel ForView(ActionsResponse response) =>
        new() { Mode = EditorMode.View, Response = response };
    
    public static ActionsEditorViewModel ForEdit(ActionsResponse response) =>
        new() 
        { 
            Mode = EditorMode.Edit, 
            Response = response,
            UpdateRequest = new UpdateActionsRequest
            {
                ActionsID = response.ActionsID,
                ActionsName = response.ActionsName,
                Description = response.Description,
                IsActionTaken = response.IsActionTaken,
                IsGlobal = response.IsGlobal,
                IsActionReassignment = response.IsActionReassignment,
                IsActionReactivation = response.IsActionReactivation,
                IsActionEscalation = response.IsActionEscalation,
                IsActionDelayEscalation = response.IsActionDelayEscalation,
                IsFeedbackAction = response.IsFeedbackAction,
                IsRootCause = response.IsRootCause,
                IsStatusAction = response.IsStatusAction,
                Active = response.Active
            }
        };
    
    public static ActionsEditorViewModel ForCreate() =>
        new() 
        { 
            Mode = EditorMode.Create,
            CreateRequest = new CreateActionsRequest()
        };
}