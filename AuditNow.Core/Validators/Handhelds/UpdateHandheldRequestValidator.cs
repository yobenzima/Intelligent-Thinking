using AuditNow.Core.Common;
using AuditNow.Core.Models.ViewModels.Handhelds;

using FluentValidation;

namespace AuditNow.Core.Validators.Handhelds;

public class UpdateHandheldRequestValidator : AbstractValidator<UpdateHandheldRequest>
{
    public UpdateHandheldRequestValidator()
    {
        RuleFor(x => x.HandheldID)
            .NotEmpty()
            .WithMessage("Handheld ID is required")
            .GreaterThan(0)
            .WithMessage("Handheld ID must be greater than 0");
        RuleFor(x => x.HandheldName)
            .NotEmpty()
            .WithMessage("Handheld name is required")
            .MaximumLength(100)
            .WithMessage("Handheld name cannot exceed 100 characters");
        RuleFor(x => x.SQLUser)
            .MaximumLength(FieldLengths.ShortText)
            .WithMessage($"SQL Username cannot exceed {FieldLengths.ShortText} characters");
        RuleFor(x => x.SQLPassword)
            .MaximumLength(FieldLengths.ShortText)
            .WithMessage($"SQL Password cannot exceed {FieldLengths.ShortText} characters");
    }
}
