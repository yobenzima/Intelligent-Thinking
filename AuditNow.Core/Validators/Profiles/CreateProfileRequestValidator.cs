using AuditNow.Core.Common;
using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.Profiles;
using FluentValidation;

namespace AuditNow.Core.Validators.Profiles;

public class CreateProfileRequestValidator : AbstractValidator<CreateProfileRequest>
{
    public CreateProfileRequestValidator()
    {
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
