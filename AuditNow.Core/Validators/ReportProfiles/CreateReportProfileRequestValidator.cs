using AuditNow.Core.Models.ViewModels.ReportProfiles;

using FluentValidation;

using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.Core.Validators.ReportProfiles;

public class CreateReportProfileRequestValidator : AbstractValidator<CreateReportProfileRequest>
{
    public CreateReportProfileRequestValidator()
    {
        RuleFor(x => x.ReportProfileName)
            .NotEmpty().WithMessage("Report profile name is required.")
            .MaximumLength(100).WithMessage("Report profile name cannot exceed 100 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Description cannot exceed 500 characters.");

        RuleFor(x => x.UpdatedBy)
            .NotEmpty().WithMessage("Updated by is required.")
            .MaximumLength(50).WithMessage("Updated by cannot exceed 50 characters.");
    }
}