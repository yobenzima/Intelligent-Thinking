using AuditNow.Core.Models.ViewModels.Settings;
using FluentValidation;

namespace AuditNow.Core.Validators.Settings;

public class CreateSettingsRequestValidator : AbstractValidator<CreateSettingsRequest>
{
    public CreateSettingsRequestValidator()
    {
    }
}
