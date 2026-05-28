using AuditNow.Core.Models.ViewModels.Audits;
using FluentValidation;

namespace AuditNow.Core.Validators.Audits;

public class UpdateAuditRequestValidator : AbstractValidator<UpdateAuditRequest>
{
    public UpdateAuditRequestValidator()
    {
    }
}
