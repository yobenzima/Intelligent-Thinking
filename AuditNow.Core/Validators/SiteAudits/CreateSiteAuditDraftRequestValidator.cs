using AuditNow.Core.Models.ViewModels.SiteAudits;

using FluentValidation;

namespace AuditNow.Core.Validators.SiteAudits;

public class CreateSiteAuditDraftRequestValidator : AbstractValidator<CreateSiteAuditDraftRequest>
{
    public CreateSiteAuditDraftRequestValidator()
    {
        RuleFor(x => x.AuditID).GreaterThan(0).WithMessage("AuditID must be greater than 0.");
        RuleFor(x => x.AccountID).GreaterThan(0).WithMessage("AccountID must be greater than 0.");
        RuleFor(x => x.SiteID).GreaterThan(0).WithMessage("SiteID must be greater than 0.");
        RuleFor(x => x.AssignedUserID).GreaterThan(0).WithMessage("AssignedUserID must be greater than 0.");
        RuleFor(x => x.GeoLocationID).GreaterThan(0).WithMessage("GeoLocationID must be greater than 0.");

        RuleFor(x => x.DateDue)
            .GreaterThanOrEqualTo(x => x.OriginalDateDue!.Value)
            .When(x => x.DateDue.HasValue && x.OriginalDateDue.HasValue)
            .WithMessage("DateDue cannot be earlier than OriginalDateDue.");
    }
}
