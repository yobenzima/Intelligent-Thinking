using AuditNow.Core.Models.ViewModels.Locations;
using FluentValidation;

namespace AuditNow.Core.Validators.Locations;

public class CreateLocationRequestValidator : AbstractValidator<CreateLocationRequest>
{
    public CreateLocationRequestValidator()
    {
    }
}
