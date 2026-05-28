using AuditNow.Core.Models.ViewModels.Audits;
using FluentValidation;

namespace AuditNow.Core.Validators.Audits;

public class CreateAuditRequestValidator : AbstractValidator<CreateAuditRequest>
{
    public CreateAuditRequestValidator()
    {
    }
}
