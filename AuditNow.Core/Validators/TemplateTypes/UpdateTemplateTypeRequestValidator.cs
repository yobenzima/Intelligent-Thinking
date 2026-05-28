using AuditNow.Core.Models.ViewModels.TemplateTypes;

using FluentValidation;

using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.Core.Validators.TemplateTypes;

public class UpdateTemplateTypeRequestValidator : AbstractValidator<UpdateTemplateTypeRequest>
{
    public UpdateTemplateTypeRequestValidator()
    {
        RuleFor(x => x.TemplateTypeID)
            .GreaterThan(0).WithMessage("Template Type ID must be greater than 0.");
        RuleFor(x => x.TemplateTypeName)
            .NotEmpty().WithMessage("Template Type Name is required.")
            .MaximumLength(100).WithMessage("Template Type Name must not exceed 100 characters.");
    }
}
