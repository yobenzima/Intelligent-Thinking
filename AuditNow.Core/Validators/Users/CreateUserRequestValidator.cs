using AuditNow.Core.Models.ViewModels.Users;

using FluentValidation;

using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.Core.Validators.Users;

public class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
{
    public CreateUserRequestValidator()
    {
        RuleFor(x => x.UserName)
            .NotEmpty().WithMessage("User name is required")
            .MaximumLength(12).WithMessage("User name must not exceed 12 characters");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required")
            .MaximumLength(25).WithMessage("Password must not exceed 25 characters");

        RuleFor(x => x.ConfirmPassword)
            .NotEmpty().WithMessage("Confirm password is required")
            .Equal(x => x.Password).WithMessage("Passwords do not match");

        RuleFor(x => x.Hint)
            .MaximumLength(100).WithMessage("Hint must not exceed 100 characters");

        RuleFor(x => x.Salutation)
            .NotEmpty().WithMessage("Salutation is required")
            .MaximumLength(12).WithMessage("Salutation must not exceed 12 characters");

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required")
            .MaximumLength(25).WithMessage("First name must not exceed 25 characters");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required")
            .MaximumLength(25).WithMessage("Last name must not exceed 25 characters");

        RuleFor(x => x.JobTitle)
            .MaximumLength(50).WithMessage("Job title must not exceed 50 characters");

        RuleFor(x => x.ResponsiblePersonID)
            .GreaterThan(0).When(x => x.ResponsiblePersonID.HasValue)
            .WithMessage("Responsible person ID must be greater than 0");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .MaximumLength(125).WithMessage("Email must not exceed 125 characters");

        RuleFor(x => x.Address1).MaximumLength(75).WithMessage("Address1 must not exceed 75 characters  ");
        RuleFor(x => x.Address2).MaximumLength(75).WithMessage("Address2 must not exceed 75 characters  ");
        RuleFor(x => x.Address3).MaximumLength(75).WithMessage("Address3 must not exceed 75 characters  ");
        RuleFor(x => x.Address4).MaximumLength(75).WithMessage("Address4 must not exceed 75 characters  ");

        RuleFor(x => x.PostCode)
            .MaximumLength(15).WithMessage("Post code must not exceed 15 characters");

        RuleFor(x => x.Telephone)
            .MaximumLength(25).WithMessage("Telephone must not exceed 25 characters");

        RuleFor(x => x.Fax)
            .MaximumLength(25).WithMessage("Fax must not exceed 25 characters");

        RuleFor(x => x.Mobile)
            .MaximumLength(25).WithMessage("Mobile must not exceed 25 characters");

        // Rules for boolean properties are not necessary as they will always be valid (true or false)

        RuleFor(x => x.UserProfileID)
            .GreaterThan(0).When(x => x.UserProfileID.HasValue)
            .WithMessage("User profile ID must be greater than 0");

        RuleFor(x => x.HandheldProfileID)
            .GreaterThan(0).When(x => x.HandheldProfileID.HasValue)
            .WithMessage("Handheld profile ID must be greater than 0");

        RuleFor(x => x.ManagerNameID)
            .GreaterThan(0).When(x => x.ManagerNameID.HasValue)
            .WithMessage("Manager name ID must be greater than 0");

        RuleFor(x => x.CostValue)
            .GreaterThanOrEqualTo(0).When(x => x.CostValue.HasValue)
            .WithMessage("Cost value must be greater than or equal to 0");

        RuleFor(x => x.AuditDaysBack)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Audit days back must be 0 or greater");

        RuleFor(x => x.AuditDaysForward)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Audit days forward must be 0 or greater");

        RuleFor(x => x.ReportPermissionID)
            .GreaterThan(0).When(x => x.ReportPermissionID.HasValue)
            .WithMessage("Report permission ID must be greater than 0");
    }
}
