using AuditNow.Core.Models.ViewModels.Accounts;
using FluentValidation;

namespace AuditNow.Core.Validators.Accounts;

public class CreateAccountsRequestValidator : AbstractValidator<CreateAccountsRequest>
{
    public CreateAccountsRequestValidator()
    {
    }
}
