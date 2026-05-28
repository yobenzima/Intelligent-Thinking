using AuditNow.Core.Models.ViewModels.Sites;

using FluentValidation;

using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.Core.Validators.Sites;

public class UpdateSiteRequestValidator : AbstractValidator<UpdateSiteRequest>
{
    public UpdateSiteRequestValidator()
    {
        RuleFor(x => x.SiteId).GreaterThan(0).WithMessage("SiteId must be greater than 0.");
        RuleFor(x => x.AccountID).NotEmpty().WithMessage("AccountID is required.");
        RuleFor(x => x.SiteName)
            .NotEmpty().WithMessage("SiteName is required.")
            .MaximumLength(75).WithMessage("SiteName cannot exceed 75 characters.");
        RuleFor(x => x.LogoSameAsAccount)
            .Must(x => x == 0 || x == 1).WithMessage("LogoSameAsAccount must be either 0 or 1.");
        RuleFor(x => x.LastUpdated)
            .LessThanOrEqualTo(DateTime.Now).WithMessage("LastUpdated cannot be in the future.");
        RuleFor(x => x.Address1)
            .NotEmpty().WithMessage("Address1 is required.")
            .MaximumLength(75).WithMessage("Address1 cannot exceed 75 characters.");
        RuleFor(x => x.Address2)
            .NotEmpty().WithMessage("Address2 is required.")
            .MaximumLength(75).WithMessage("Address2 cannot exceed 75 characters.");
        RuleFor(x => x.SiteNumber)
            .MaximumLength(50).WithMessage("SiteNumber cannot exceed 50 characters.");
        RuleFor(x => x.SiteName)
            .MaximumLength(75).WithMessage("SiteName cannot exceed 75 characters.");
        RuleFor(x => x.Logo)
            .Must(img => img == null || img.Length <= 8000).WithMessage("Logo cannot exceed 8000 bytes.");
        RuleFor(x => x.LogoPath)
            .MaximumLength(150).WithMessage("LogoPath cannot exceed 150 characters.");
        RuleFor(x => x.Telephone)
            .MaximumLength(50).WithMessage("Telephone cannot exceed 50 characters.");
        RuleFor(x => x.Fax)
            .MaximumLength(50).WithMessage("Fax cannot exceed 50 characters.");
        RuleFor(x => x.Email)
            .MaximumLength(175).WithMessage("Email cannot exceed 175 characters.");
        RuleFor(x => x.Website)
            .MaximumLength(200).WithMessage("Website cannot exceed 200 characters.");
        RuleFor(x => x.Address3)
            .MaximumLength(75).WithMessage("Address3 cannot exceed 75 characters.");
        RuleFor(x => x.Address4)
            .MaximumLength(75).WithMessage("Address4 cannot exceed 75 characters.");
        RuleFor(x => x.PostCode)
            .MaximumLength(15).WithMessage("PostCode cannot exceed 15 characters.");
        RuleFor(x => x.OpenMF)
            .MaximumLength(25).WithMessage("OpenMF cannot exceed 25 characters.");
        RuleFor(x => x.CloseMF)
            .MaximumLength(25).WithMessage("CloseMF cannot exceed 25 characters.");
        RuleFor(x => x.OpenSat)
            .MaximumLength(25).WithMessage("OpenSat cannot exceed 25 characters.");
        RuleFor(x => x.CloseSat)
            .MaximumLength(25).WithMessage("CloseSat cannot exceed 25 characters.");
        RuleFor(x => x.OpenSun)
            .MaximumLength(25).WithMessage("OpenSun cannot exceed 25 characters.");
        RuleFor(x => x.CloseSun)
            .MaximumLength(25).WithMessage("CloseSun cannot exceed 25 characters.");
        RuleFor(x => x.UpdatedBy)
            .NotEmpty().WithMessage("UpdatedBy is required.")
            .MaximumLength(25).WithMessage("UpdatedBy cannot exceed 25 characters.");
    }
}
