using FluentValidation;
using AuditNow.Core.Models.ViewModels.AuditGroup;

namespace AuditNow.Core.Validators.AuditGroup;

public class UpdateAuditGroupRequestValidator : AbstractValidator<UpdateAuditGroupRequest>
{
    public UpdateAuditGroupRequestValidator()
    {
        RuleFor(x => x.AuditGroupID)
            .GreaterThan(0)
            .WithMessage("Valid Audit Group ID is required");

        RuleFor(x => x.AuditGroupName)
            .NotEmpty()
            .WithMessage("Audit group name is required")
            .MaximumLength(200)
            .WithMessage("Audit group name cannot exceed 200 characters");

        RuleFor(x => x.Comments)
            .MaximumLength(1000)
            .WithMessage("Comments cannot exceed 1000 characters")
            .When(x => !string.IsNullOrEmpty(x.Comments));
    }
}