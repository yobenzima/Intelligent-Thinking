using AuditNow.Core.Models.ViewModels.QuestionCategorys;
using FluentValidation;

namespace AuditNow.Core.Validators.QuestionCategorys;

public class UpdateQuestionCategoryRequestValidator : AbstractValidator<UpdateQuestionCategoryRequest>
{
    public UpdateQuestionCategoryRequestValidator()
    {
    }
}
