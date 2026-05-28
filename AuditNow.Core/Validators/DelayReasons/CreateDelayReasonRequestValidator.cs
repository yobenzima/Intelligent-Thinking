using AuditNow.Core.Models.ViewModels.DelayReasons;
using FluentValidation;

namespace AuditNow.Core.Validators.DelayReasons;

public class CreateDelayReasonRequestValidator : AbstractValidator<CreateDelayReasonRequest>
{
    public CreateDelayReasonRequestValidator()
    {
    }
}
