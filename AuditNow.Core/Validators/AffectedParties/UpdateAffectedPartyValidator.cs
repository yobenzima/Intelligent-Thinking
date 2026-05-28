using AuditNow.Core.Models.ViewModels.AffectedParties;

using FluentValidation;

using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.Core.Validators.AffectedParties;

public class UpdateAffectedPartyValidator : AbstractValidator<UpdateAffectedPartyRequest>
{
    public UpdateAffectedPartyValidator()
    {
        RuleFor(x => x.AffectedPartyID)
            .GreaterThan(0)
                .WithMessage("Invalid Affected Party ID");
        RuleFor(x => x.AffectedPartyName)
            .NotEmpty()
                .WithMessage("Affected Party name is required")
            .MaximumLength(100)
                .WithMessage("Affected Party name cannot exceed 100 characters")
            .Matches(@"^[a-zA-Z0-9\s\-_]+$")
                .WithMessage("Affected Party name can only contain letters, numbers, spaces, hyphens, and underscores");
        RuleFor(x => x.Comments)
            .MaximumLength(500)
                .WithMessage("Comments cannot exceed 500 characters")
            .When(x => !string.IsNullOrEmpty(x.Comments));
    }
}
