using AuditNow.Core.Models.ViewModels.SiteAudits;

using FluentValidation;

using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.Core.Validators.SiteAudits;

public class UpdateSiteAuditRequestValidator : AbstractValidator<UpdateSiteAuditRequest>
{
    public UpdateSiteAuditRequestValidator()
    {
        RuleFor(x => x.SiteAuditID).GreaterThan(0).WithMessage("SiteAuditID must be greater than 0.");
        RuleFor(x => x.AuditID).GreaterThan(0).WithMessage("AuditID must be greater than 0.");
        RuleFor(x => x.AccountID).GreaterThan(0).WithMessage("AccountID must be greater than 0.");
        RuleFor(x => x.SiteID).GreaterThan(0).WithMessage("SiteID must be greater than 0.");
        RuleFor(x => x.AssignedUserID).GreaterThan(0).WithMessage("AssignedUserID must be greater than 0.");
        RuleFor(x => x.GeoLocationID).GreaterThan(0).WithMessage("GeoLocationID must be greater than 0.");
        RuleFor(x => x.AuditApproved).NotNull().WithMessage("AuditApproved must be specified.");
        RuleFor(x => x.IsComplete).NotNull().WithMessage("IsComplete must be specified.");
        RuleFor(x => x.ActionsNotRequired).NotNull().WithMessage("ActionsNotRequired must be specified.");
        RuleFor(x => x.CommentsNotRequired).NotNull().WithMessage("CommentsNotRequired must be specified.");
        RuleFor(x => x.IncidentsLogged).NotNull().WithMessage("IncidentsLogged must be specified.");
        RuleFor(x => x.OriginalDateDue)
            .Must(date => date > DateTime.MinValue)
            .WithMessage("OriginalDateDue must be a valid date.");
        RuleFor(x => x.DateDue)
            .Must(date => date > DateTime.MinValue)
            .WithMessage("DateDue must be a valid date.")
            .GreaterThanOrEqualTo(x => x.OriginalDateDue)
            .WithMessage("DateDue cannot be earlier than OriginalDateDue.");
    }
}
