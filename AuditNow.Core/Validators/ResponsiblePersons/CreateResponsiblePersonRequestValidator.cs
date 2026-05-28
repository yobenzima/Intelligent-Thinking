using AuditNow.Core.Models.ViewModels.ResponsiblePersons;
using FluentValidation;

namespace AuditNow.Core.Validators.ResponsiblePersons;

public class CreateResponsiblePersonRequestValidator : AbstractValidator<CreateResponsiblePersonRequest>
{
    public CreateResponsiblePersonRequestValidator()
    {
    }
}
