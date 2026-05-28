using AuditNow.Core.Models.ViewModels.Actions;

using FluentValidation;

using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.Core.Validators.Actions;

public class CreateActionsRequestValidator : AbstractValidator<CreateActionsRequest>
{
    public CreateActionsRequestValidator()
    {
        RuleFor(x => x.ActionsName)
            .NotEmpty()
            .WithMessage("Action name is required")
            .MaximumLength(100)
            .WithMessage("Action name cannot exceed 100 characters");
        RuleFor(x => x.Description)
            .MaximumLength(1000)
            .WithMessage("Description cannot exceed 1000 characters")
            .When(x => !string.IsNullOrEmpty(x.Description));
        RuleFor(x => x.IsActionEscalation)
            .NotNull()
            .WithMessage("IsActionEscalation must be provided");
        RuleFor(x => x.IsActionDelayEscalation)
            .NotNull()
            .WithMessage("IsActionDelayEscalation must be provided");
        RuleFor(x => x.IsRootCause)
            .NotNull()
            .WithMessage("IsRootCause must be provided");
        RuleFor(x => x.IsStatusAction)
            .NotNull()
            .WithMessage("IsStatusAction must be provided");
        RuleFor(x => x.IsFeedbackAction)
             .NotNull()
             .WithMessage("IsFeedbackAction must be provided");
        RuleFor(x => x.IsActionReassignment)
            .NotNull()
            .WithMessage("IsActionReassignment must be provided");
        RuleFor(x => x.IsActionReactivation)
            .NotNull()
            .WithMessage("IsActionReactivation must be provided");
        RuleFor(x => x.IsGlobal)
            .NotNull()
            .WithMessage("IsGlobal must be provided");
        RuleFor(x => x.LastUpdated)
            .LessThanOrEqualTo(DateTime.Now)
            .WithMessage("Last updated cannot be in the future")
            .When(x => x.LastUpdated.HasValue);
        RuleFor(x => x.UpdatedBy)
            .MaximumLength(100)
            .WithMessage("Updated by cannot exceed 100 characters")
            .When(x => !string.IsNullOrEmpty(x.UpdatedBy));
    }
}
