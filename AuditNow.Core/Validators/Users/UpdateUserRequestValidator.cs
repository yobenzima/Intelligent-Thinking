using AuditNow.Core.Models.ViewModels.Users;
using FluentValidation;

namespace AuditNow.Core.Validators.Users;

public class UpdateUserRequestValidator : AbstractValidator<UpdateUserRequest>
{
    public UpdateUserRequestValidator()
    {
        RuleFor(x => x.UserID)
            .GreaterThan(0)
            .WithMessage("User ID must be greater than 0");

        RuleFor(x => x.UserName)
            .NotEmpty().WithMessage("User name is required")
            .MaximumLength(12).WithMessage("User name must not exceed 12 characters");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required")
            .MaximumLength(25).WithMessage("Password must not exceed 25 characters");

        RuleFor(x => x.Hint)
            .MaximumLength(50).WithMessage("Hint must not exceed 50 characters");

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

        RuleFor(x => x.Email)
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
    }
}
