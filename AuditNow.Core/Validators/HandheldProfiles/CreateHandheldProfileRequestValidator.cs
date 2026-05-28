using AuditNow.Core.Models.ViewModels.HandheldProfiles;
using FluentValidation;

namespace AuditNow.Core.Validators.HandheldProfiles;

public class CreateHandheldProfileRequestValidator : AbstractValidator<CreateHandheldProfileRequest>
{
    public CreateHandheldProfileRequestValidator()
    {
    }
}
