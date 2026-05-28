using AuditNow.Core.Models.ViewModels.Accounts;
using FluentValidation;

namespace AuditNow.Core.Validators.Accounts;

public class UpdateAccountsRequestValidator : AbstractValidator<UpdateAccountsRequest>
{
    public UpdateAccountsRequestValidator()
    {
    }
}
