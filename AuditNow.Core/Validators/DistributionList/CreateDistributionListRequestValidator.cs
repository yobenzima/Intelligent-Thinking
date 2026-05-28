using AuditNow.Core.Models.ViewModels.DistributionLists;

using FluentValidation;

namespace AuditNow.Core.Validators.DistributionList;

public class CreateDistributionListRequestValidator : AbstractValidator<CreateDistributionListRequest>
{
    public CreateDistributionListRequestValidator()
    {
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
