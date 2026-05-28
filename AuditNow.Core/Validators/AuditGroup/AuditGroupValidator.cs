using AuditNow.Core.Models.ViewModels.AuditGroup;

using FluentValidation;

namespace AuditNow.Core.Validators.AuditGroup;

/// <summary>
/// Validator for AuditGroupViewModel used by both Web and API
/// </summary>
public class AuditGroupValidator : AbstractValidator<AuditGroupViewModel>
{
    public AuditGroupValidator()
    {
        RuleFor(x => x.AuditGroup)
            .NotEmpty()
                .WithMessage("Audit Group name is required")
            .MaximumLength(100)
                .WithMessage("Audit Group name cannot exceed 100 characters")
            .Matches(@"^[a-zA-Z0-9\s\-_]+$")
                .WithMessage("Audit Group name can only contain letters, numbers, spaces, hyphens, and underscores");

        RuleFor(x => x.Comments)
            .MaximumLength(500)
                .WithMessage("Comments cannot exceed 500 characters")
            .When(x => !string.IsNullOrEmpty(x.Comments));

        RuleFor(x => x.Active)
            .NotNull()
                .WithMessage("Active status is required");

        When(x => x.AuditGroupID > 0, () =>
        {
            RuleFor(x => x.AuditGroupID)
                .GreaterThan(0)
                    .WithMessage("Invalid Audit Group ID");
        });
    }
}