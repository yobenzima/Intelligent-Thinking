using AuditNow.Core.Models.ViewModels.IncidentTypes;
using FluentValidation;

namespace AuditNow.Core.Validators.IncidentTypes;

public class CreateIncidentTypeRequestValidator : AbstractValidator<CreateIncidentTypeRequest>
{
    public CreateIncidentTypeRequestValidator()
    {
    }
}
