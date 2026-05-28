using AuditNow.Core.Models.ViewModels.QuestionCategorys;
using FluentValidation;

namespace AuditNow.Core.Validators.QuestionCategorys;

public class CreateQuestionCategoryRequestValidator : AbstractValidator<CreateQuestionCategoryRequest>
{
    public CreateQuestionCategoryRequestValidator()
    {
    }
}
