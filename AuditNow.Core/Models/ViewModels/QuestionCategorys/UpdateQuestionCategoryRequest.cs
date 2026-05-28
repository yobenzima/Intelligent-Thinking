namespace AuditNow.Core.Models.ViewModels.QuestionCategorys;

public record UpdateQuestionCategoryRequest
{
    public int Id { get; init; }
    public string? Name { get; init; }
    public string? Description { get; init; }
    public bool Active { get; init; } = true;
}
