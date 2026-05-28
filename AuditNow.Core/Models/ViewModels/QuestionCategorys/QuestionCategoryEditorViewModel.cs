using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.QuestionCategorys;

public class QuestionCategoryEditorViewModel
{
    public EditorMode Mode { get; init; }

    public QuestionCategoryResponse? Response { get; init; }
    public CreateQuestionCategoryRequest? CreateRequest { get; init; }
    public UpdateQuestionCategoryRequest? UpdateRequest { get; init; }

    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;

    public static QuestionCategoryEditorViewModel ForView(QuestionCategoryResponse response) =>
        new() { Mode = EditorMode.View, Response = response };

    public static QuestionCategoryEditorViewModel ForEdit(QuestionCategoryResponse response) =>
        new()
        {
            Mode = EditorMode.Edit,
            Response = response,
            UpdateRequest = new UpdateQuestionCategoryRequest
            {
                Id = response.Id,
                Name = response.Name,
                Description = response.Description,
                Active = response.Active
            }
        };

    public static QuestionCategoryEditorViewModel ForCreate() =>
        new() { Mode = EditorMode.Create, CreateRequest = new CreateQuestionCategoryRequest() };
}
