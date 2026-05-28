using AuditNow.Core.Models.ViewModels.IncidentTypes;
using FluentValidation;

namespace AuditNow.Core.Validators.IncidentTypes;

public class UpdateIncidentTypeRequestValidator : AbstractValidator<UpdateIncidentTypeRequest>
{
    public UpdateIncidentTypeRequestValidator()
    {
    }
}
