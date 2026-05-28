using AuditNow.Core.Models.ViewModels.Settings;
using FluentValidation;

namespace AuditNow.Core.Validators.Settings;

public class UpdateSettingsRequestValidator : AbstractValidator<UpdateSettingsRequest>
{
    public UpdateSettingsRequestValidator()
    {
    }
}
