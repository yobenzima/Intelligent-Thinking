using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.Actions;

/// <summary>
/// Wrapper ViewModel for the actions question category editor partial view
/// </summary>
public class ActionsQuestionCategoryEditorViewModel
{
    public EditorMode Mode { get; init; }
    
    // For View and Edit modes
    public ActionsQuestionCategoryResponse? Response { get; init; }
    
    // For Create mode
    public CreateActionsQuestionCategoryRequest? CreateRequest { get; init; }
    
    // For Edit mode
    public UpdateActionsQuestionCategoryRequest? UpdateRequest { get; init; }
    
    // Convenience properties
    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;
    
    public int ActionQuestionCategoryID => Response?.ActionQuestionCategoryID ?? UpdateRequest?.ActionQuestionCategoryID ?? 0;
    public int QuestionCategoryID => Response?.QuestionCategoryID ?? UpdateRequest?.QuestionCategoryID ?? CreateRequest?.QuestionCategoryID ?? 0;
    public int ActionsID => Response?.ActionsID ?? UpdateRequest?.ActionsID ?? CreateRequest?.ActionsID ?? 0;
    public bool IsActionMandatory => Response?.IsActionMandatory ?? UpdateRequest?.IsActionMandatory ?? CreateRequest?.IsActionMandatory ?? false;
    public int OrderBy => Response?.OrderBy ?? UpdateRequest?.OrderBy ?? CreateRequest?.OrderBy ?? 0;
    public bool Active => Response?.Active ?? UpdateRequest?.Active ?? true;
    public DateTime? LastUpdated => Response?.LastUpdated;
    public string? UpdatedBy => Response?.UpdatedBy;
    
    // Factory methods for clean instantiation
    public static ActionsQuestionCategoryEditorViewModel ForView(ActionsQuestionCategoryResponse response) =>
        new() { Mode = EditorMode.View, Response = response };
    
    public static ActionsQuestionCategoryEditorViewModel ForEdit(ActionsQuestionCategoryResponse response) =>
        new() 
        { 
            Mode = EditorMode.Edit, 
            Response = response,
            UpdateRequest = new UpdateActionsQuestionCategoryRequest
            {
                ActionQuestionCategoryID = response.ActionQuestionCategoryID,
                QuestionCategoryID = response.QuestionCategoryID,
                ActionsID = response.ActionsID,
                IsActionMandatory = response.IsActionMandatory,
                OrderBy = response.OrderBy,
                Active = response.Active
            }
        };
    
    public static ActionsQuestionCategoryEditorViewModel ForCreate() =>
        new() 
        { 
            Mode = EditorMode.Create,
            CreateRequest = new CreateActionsQuestionCategoryRequest()
        };
}
