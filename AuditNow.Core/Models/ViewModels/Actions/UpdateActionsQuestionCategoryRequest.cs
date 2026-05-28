namespace AuditNow.Core.Models.ViewModels.Actions;

/// <summary>
/// Command model for updating an existing actions question category
/// </summary>
public record UpdateActionsQuestionCategoryRequest
{
    public int ActionQuestionCategoryID { get; init; }
    public int QuestionCategoryID { get; init; }
    public int ActionsID { get; init; }
    public bool IsActionMandatory { get; init; }
    public int OrderBy { get; init; }
    public bool Active { get; init; }
    // LastUpdated, UpdatedBy are set by the system
}
