using AuditNow.Core.Models.ViewModels.HandheldProfiles;
using FluentValidation;

namespace AuditNow.Core.Validators.HandheldProfiles;

public class UpdateHandheldProfileRequestValidator : AbstractValidator<UpdateHandheldProfileRequest>
{
    public UpdateHandheldProfileRequestValidator()
    {
    }
}
