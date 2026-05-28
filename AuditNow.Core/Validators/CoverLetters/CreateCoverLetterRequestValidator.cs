
using AuditNow.Core.Models.ViewModels.CoverLetters;

using FluentValidation;

using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.Core.Validators.CoverLetters;

public class CreateCoverLetterRequestValidator : AbstractValidator<CreateCoverLetterRequest>
{
    public CreateCoverLetterRequestValidator()
    {
        RuleFor(x => x.CoverLetterName)
            .NotEmpty()
            .WithMessage("Cover letter name is required")
            .MaximumLength(50)
            .WithMessage("Cover letter name cannot exceed 50 characters");
        RuleFor(x => x.CoverLetterText)
            .NotEmpty()
            .WithMessage("Cover letter text is required");
    }
}
