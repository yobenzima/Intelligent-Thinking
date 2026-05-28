using AuditNow.Core.Models.ViewModels.Statuses;
using FluentValidation;

namespace AuditNow.Core.Validators.Status;

public class UpdateStatusRequestValidator : AbstractValidator<UpdateStatusRequest>
{
    public UpdateStatusRequestValidator()
    {
    }
}
