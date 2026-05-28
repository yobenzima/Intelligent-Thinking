using AuditNow.Core.Models.ViewModels.RiskPrioritys;
using FluentValidation;

namespace AuditNow.Core.Validators.RiskPrioritys;

public class UpdateRiskPriorityRequestValidator : AbstractValidator<UpdateRiskPriorityRequest>
{
    public UpdateRiskPriorityRequestValidator()
    {
    }
}
