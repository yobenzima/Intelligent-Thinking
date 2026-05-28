using AuditNow.Core.Models.ViewModels.UserRoles;
using FluentValidation;

namespace AuditNow.Core.Validators.UserRoles;

public class UpdateUserRoleRequestValidator : AbstractValidator<UpdateUserRoleRequest>
{
    public UpdateUserRoleRequestValidator()
    {
    }
}
