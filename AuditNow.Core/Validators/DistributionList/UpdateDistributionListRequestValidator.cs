using AuditNow.Core.Models.ViewModels.DistributionLists;

using FluentValidation;

using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.Core.Validators.DistributionList;

public class UpdateDistributionListRequestValidator : AbstractValidator<UpdateDistributionListRequest>
{
    public UpdateDistributionListRequestValidator()
    {
        RuleFor(x => x.DistributionListID)
            .NotEmpty()
            .WithMessage("Distribution List ID is required")
            .GreaterThan(0)
            .WithMessage("Distribution List ID must be greater than 0");
        RuleFor(x => x.DistributionListName)
            .NotEmpty()
            .WithMessage("Distribution List name is required")
            .MaximumLength(100)
            .WithMessage("Distribution List name cannot exceed 100 characters");
        RuleFor(x => x.Description)
            .MaximumLength(250)
            .WithMessage("Description cannot exceed 250 characters");
    }
}
