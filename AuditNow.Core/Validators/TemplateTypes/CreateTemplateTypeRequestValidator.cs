using AuditNow.Core.Models.ViewModels.TemplateTypes;

using FluentValidation;

using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.Core.Validators.TemplateTypes;

public class CreateTemplateTypeRequestValidator : AbstractValidator<CreateTemplateTypeRequest>
{
    public CreateTemplateTypeRequestValidator()
    {
        RuleFor(x => x.TemplateTypeName)
            .NotEmpty().WithMessage("Template Type Name is required.")
            .MaximumLength(100).WithMessage("Template Type Name must not exceed 100 characters.");
    }
}
