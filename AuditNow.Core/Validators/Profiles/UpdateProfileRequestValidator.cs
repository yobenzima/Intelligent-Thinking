using AuditNow.Core.Common;
using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.Profiles;

using FluentValidation;

using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.Core.Validators.Profiles;

public class UpdateProfileRequestValidator : AbstractValidator<UpdateProfileRequest>
{
    public UpdateProfileRequestValidator()
    {
        RuleFor(x => x.ProfileID)
            .NotEmpty()
            .WithMessage("Profile ID is required")
            .GreaterThan(0)
            .WithMessage("Profile ID must be greater than 0");
        RuleFor(x => x.ProfileName)
            .NotEmpty()
            .WithMessage("Profile name is required")
            .MaximumLength(50)
            .WithMessage("Profile name cannot exceed 50 characters");
        RuleFor(x => x.ProfileComments)
            .MaximumLength(FieldLengths.LongText)
            .WithMessage($"Profile comments cannot exceed {FieldLengths.LongText} characters");
    }
}
