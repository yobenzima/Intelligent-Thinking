using AuditNow.Core.Models.ViewModels.QuestionTypes;
using FluentValidation;

namespace AuditNow.Core.Validators.QuestionTypes;

public class CreateQuestionTypeRequestValidator : AbstractValidator<CreateQuestionTypeRequest>
{
    public CreateQuestionTypeRequestValidator()
    {
    }
}
