using AuditNow.Core.Models.ViewModels.Contacts;

using FluentValidation;

namespace AuditNow.Core.Validators.Contacts;

/// <summary>
/// FluentValidation validator for UpdateContactRequest.
/// Validates contact update operations.
/// </summary>
public class UpdateContactRequestValidator : AbstractValidator<UpdateContactRequest>
{
    public UpdateContactRequestValidator()
    {
        // ContactID validation - required for updates
        RuleFor(x => x.ContactID)
            .NotEmpty()
            .WithMessage("Contact ID is required")
            .GreaterThan(0)
            .WithMessage("Contact ID must be greater than 0");

        // Salutation validation
        RuleFor(x => x.Salutation)
            .MaximumLength(12)
            .WithMessage("Salutation cannot exceed 12 characters");

        // FirstName validation - required
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage("First Name is required")
            .MaximumLength(25)
            .WithMessage("First Name cannot exceed 25 characters");

        // Lastname validation - required
        RuleFor(x => x.Lastname)
            .NotEmpty()
            .WithMessage("Last Name is required")
            .MaximumLength(25)
            .WithMessage("Last Name cannot exceed 25 characters");

        // JobTitle validation
        RuleFor(x => x.JobTitle)
            .MaximumLength(50)
            .WithMessage("Job Title cannot exceed 50 characters");

        // Email validation
        RuleFor(x => x.Email)
            .EmailAddress()
            .When(x => !string.IsNullOrWhiteSpace(x.Email))
            .WithMessage("Please enter a valid email address")
            .MaximumLength(125)
            .WithMessage("Email cannot exceed 125 characters");

        // Address validations
        RuleFor(x => x.Address1)
            .MaximumLength(75)
            .WithMessage("Address Line 1 cannot exceed 75 characters");

        RuleFor(x => x.Address2)
            .MaximumLength(75)
            .WithMessage("Address Line 2 cannot exceed 75 characters");

        RuleFor(x => x.Address3)
            .MaximumLength(75)
            .WithMessage("Address Line 3 cannot exceed 75 characters");

        RuleFor(x => x.Address4)
            .MaximumLength(75)
            .WithMessage("Address Line 4 cannot exceed 75 characters");

        // PostCode validation
        RuleFor(x => x.PostCode)
            .MaximumLength(15)
            .WithMessage("Post Code cannot exceed 15 characters");

        // Phone number validations
        RuleFor(x => x.Tel)
            .MaximumLength(25)
            .WithMessage("Telephone cannot exceed 25 characters")
            .Matches(@"^[\d\s\-\+\(\)]*$")
            .When(x => !string.IsNullOrWhiteSpace(x.Tel))
            .WithMessage("Telephone contains invalid characters");

        RuleFor(x => x.Fax)
            .MaximumLength(25)
            .WithMessage("Fax cannot exceed 25 characters")
            .Matches(@"^[\d\s\-\+\(\)]*$")
            .When(x => !string.IsNullOrWhiteSpace(x.Fax))
            .WithMessage("Fax contains invalid characters");

        RuleFor(x => x.Mobile)
            .MaximumLength(25)
            .WithMessage("Mobile cannot exceed 25 characters")
            .Matches(@"^[\d\s\-\+\(\)]*$")
            .When(x => !string.IsNullOrWhiteSpace(x.Mobile))
            .WithMessage("Mobile contains invalid characters");

        // Password validation (optional for updates)
        RuleFor(x => x.Password)
            .MinimumLength(8)
            .When(x => !string.IsNullOrWhiteSpace(x.Password))
            .WithMessage("Password must be at least 8 characters long")
            .MaximumLength(50)
            .WithMessage("Password cannot exceed 50 characters");

        // At least one contact method required
        RuleFor(x => x)
            .Must(HaveAtLeastOneContactMethod)
            .WithMessage("Please provide at least one contact method (Email, Tel, or Mobile)")
            .WithName("Contact Information");

        // Email required when SendEmail is true
        RuleFor(x => x.Email)
            .NotEmpty()
            .When(x => x.SendEmail)
            .WithMessage("Email is required when 'Send Email' is enabled");

        // Mobile required when SendSMS is true
        RuleFor(x => x.Mobile)
            .NotEmpty()
            .When(x => x.SendSMS)
            .WithMessage("Mobile number is required when 'Send SMS' is enabled");
    }

    private bool HaveAtLeastOneContactMethod(UpdateContactRequest request)
    {
        return !string.IsNullOrWhiteSpace(request.Email) ||
               !string.IsNullOrWhiteSpace(request.Tel) ||
               !string.IsNullOrWhiteSpace(request.Mobile);
    }
}
