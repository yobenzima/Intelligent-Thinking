using AuditNow.Core.Models.ViewModels.Statuses;
using FluentValidation;

namespace AuditNow.Core.Validators.Status;

public class CreateStatusRequestValidator : AbstractValidator<CreateStatusRequest>
{
    public CreateStatusRequestValidator()
    {
    }
}
