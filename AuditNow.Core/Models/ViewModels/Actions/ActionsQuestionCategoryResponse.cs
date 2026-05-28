namespace AuditNow.Core.Models.ViewModels.Actions;

/// <summary>
/// Read model for displaying actions question category data
/// </summary>
public record ActionsQuestionCategoryResponse
{
    public int ActionQuestionCategoryID { get; init; }
    public int QuestionCategoryID { get; init; }
    public int ActionsID { get; init; }
    public bool IsActionMandatory { get; init; }
    public int OrderBy { get; init; }
    public DateTime? LastUpdated { get; init; }
    public string? UpdatedBy { get; init; }
    public bool Active { get; init; }
}
