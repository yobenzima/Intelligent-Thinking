using AuditNow.Core.Common;
using AuditNow.Core.Models.ViewModels.Handhelds;

using FluentValidation;

using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.Core.Validators.Handhelds;

public class CreateHandheldRequestValidator : AbstractValidator<CreateHandheldRequest>
{
    public CreateHandheldRequestValidator()
    {
        RuleFor(x => x.HandheldName)
            .NotEmpty()
            .WithMessage("Handheld name is required")
            .MaximumLength(100)
            .WithMessage("Handheld name cannot exceed 100 characters");
        RuleFor(x => x.SQLUser )
            .MaximumLength(FieldLengths.ShortText)
            .WithMessage($"SQL Username cannot exceed {FieldLengths.ShortText} characters");
        RuleFor(x => x.SQLPassword)
            .MaximumLength(FieldLengths.ShortText)
            .WithMessage($"SQL Password cannot exceed {FieldLengths.ShortText} characters");
    }
}
