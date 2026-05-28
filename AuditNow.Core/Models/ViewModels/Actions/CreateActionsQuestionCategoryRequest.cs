namespace AuditNow.Core.Models.ViewModels.Actions;

/// <summary>
/// Command model for creating a new actions question category
/// </summary>
public record CreateActionsQuestionCategoryRequest
{
    public int QuestionCategoryID { get; init; }
    public int ActionsID { get; init; }
    public bool IsActionMandatory { get; init; }
    public int OrderBy { get; init; }
    // Active defaults to true (set in service/controller)
    // ActionQuestionCategoryID, LastUpdated, UpdatedBy are set by the system
}
