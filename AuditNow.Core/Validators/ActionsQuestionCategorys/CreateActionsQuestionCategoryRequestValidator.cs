using AuditNow.Core.Models.ViewModels.Actions;
using FluentValidation;

namespace AuditNow.Core.Validators.ActionsQuestionCategorys;

public class CreateActionsQuestionCategoryRequestValidator : AbstractValidator<CreateActionsQuestionCategoryRequest>
{
    public CreateActionsQuestionCategoryRequestValidator()
    {
    }
}
