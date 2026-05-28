namespace AuditNow.Core.Models.ViewModels.QuestionCategorys;

public record CreateQuestionCategoryRequest
{
    public string? Name { get; init; }
    public string? Description { get; init; }
    public bool Active { get; init; } = true;
}
