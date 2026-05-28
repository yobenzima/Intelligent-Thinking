using AuditNow.Core.Models.ViewModels.CoverLetters;

using FluentValidation;

using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.Core.Validators.CoverLetters;

public class UpdateCoverLetterRequestValidator : AbstractValidator<UpdateCoverLetterRequest>
{
    public UpdateCoverLetterRequestValidator()
    {
        RuleFor(x => x.CoverLetterID)
            .NotEmpty()
            .WithMessage("Cover letter ID is required")
            .GreaterThan(0)
            .WithMessage("Cover letter ID must be greater than 0");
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
