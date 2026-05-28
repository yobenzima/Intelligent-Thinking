using AuditNow.Core.Models.ViewModels.NonConformanceTypes;
using FluentValidation;

namespace AuditNow.Core.Validators.NonConformanceTypes;

public class UpdateNonConformanceTypeRequestValidator : AbstractValidator<UpdateNonConformanceTypeRequest>
{
    public UpdateNonConformanceTypeRequestValidator()
    {
    }
}
