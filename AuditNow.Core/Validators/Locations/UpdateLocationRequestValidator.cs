using AuditNow.Core.Models.ViewModels.Locations;
using FluentValidation;

namespace AuditNow.Core.Validators.Locations;

public class UpdateLocationRequestValidator : AbstractValidator<UpdateLocationRequest>
{
    public UpdateLocationRequestValidator()
    {
    }
}
