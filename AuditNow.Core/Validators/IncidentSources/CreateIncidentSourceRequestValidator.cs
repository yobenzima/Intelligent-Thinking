using AuditNow.Core.Models.ViewModels.IncidentSources;
using FluentValidation;

namespace AuditNow.Core.Validators.IncidentSources;

public class CreateIncidentSourceRequestValidator : AbstractValidator<CreateIncidentSourceRequest>
{
    public CreateIncidentSourceRequestValidator()
    {
    }
}
