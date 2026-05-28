using AuditNow.Core.Models.ViewModels.UserRoles;
using FluentValidation;

namespace AuditNow.Core.Validators.UserRoles;

public class CreateUserRoleRequestValidator : AbstractValidator<CreateUserRoleRequest>
{
    public CreateUserRoleRequestValidator()
    {
    }
}
