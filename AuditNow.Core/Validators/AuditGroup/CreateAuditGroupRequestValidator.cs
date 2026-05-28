using FluentValidation;
using AuditNow.Core.Models.ViewModels.AuditGroup;

namespace AuditNow.Core.Validators.AuditGroup;

public class CreateAuditGroupRequestValidator : AbstractValidator<CreateAuditGroupRequest>
{
    public CreateAuditGroupRequestValidator()
    {
        RuleFor(x => x.AuditGroupName)
            .NotEmpty()
            .WithMessage("Audit group name is required")
            .MaximumLength(50)
            .WithMessage("Audit group name cannot exceed 50 characters");

        RuleFor(x => x.Comments)
            .MaximumLength(1000)
            .WithMessage("Comments cannot exceed 1000 characters")
            .When(x => !string.IsNullOrEmpty(x.Comments));
    }
}