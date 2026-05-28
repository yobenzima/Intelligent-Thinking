using AuditNow.Core.Models.ViewModels.UserProfiles;

using FluentValidation;

using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.Core.Validators.UserProfiles;

public class UpdateUserProfileRequestValidator : AbstractValidator<UpdateUserProfileRequest>
{
    public UpdateUserProfileRequestValidator()
    {
        RuleFor(x => x.UserProfileID)
            .GreaterThan(0).WithMessage("User Profile ID must be greater than 0.");
        RuleFor(x => x.UserProfile)
            .NotEmpty().WithMessage("User Profile is required.")
            .MaximumLength(200).WithMessage("User Profile must not exceed 200 characters.");
        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Description must not exceed 500 characters.");
        RuleFor(x => x.LastUpdated)
            .NotEmpty().WithMessage("Last Updated is required.");
        RuleFor(x => x.UpdatedBy)
            .NotEmpty().WithMessage("Updated By is required.")
            .MaximumLength(25).WithMessage("Updated By must not exceed 25 characters.");
        RuleFor(x => x.Active)
            .InclusiveBetween(false, true);
    }
}
