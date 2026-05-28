using AuditNow.Core.Models.ViewModels.RootCauses;
using FluentValidation;

namespace AuditNow.Core.Validators.RootCauses;

public class CreateRootCauseRequestValidator : AbstractValidator<CreateRootCauseRequest>
{
    public CreateRootCauseRequestValidator()
    {
    }
}
