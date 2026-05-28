using AuditNow.Core.Models.ViewModels.EmailTemplates;

using FluentValidation;

using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.Core.Validators.EmailTemplates;

public class UpdateEmailTemplateRequestValidator : AbstractValidator<UpdateEmailTemplateRequest>
{
    public UpdateEmailTemplateRequestValidator()
    {
        RuleFor(x => x.EmailTemplateID)
            .GreaterThan(0).WithMessage("Email Template ID must be greater than 0.");
        RuleFor(x => x.EmailTemplateName)
            .NotEmpty().WithMessage("Email Template Name is required.")
            .MaximumLength(50).WithMessage("Email Template Name must not exceed 50 characters.");
        RuleFor(x => x.EmailTemplateSubject)
            .NotEmpty().WithMessage("Email Template Subject is required.")
            .MaximumLength(500).WithMessage("Email Template Subject must not exceed 500 characters.");
        RuleFor(x => x.EmailTemplateText)
            .NotEmpty().WithMessage("Email Template Text is required.");
    }
}
