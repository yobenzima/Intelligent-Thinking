using AuditNow.Core.Models.ViewModels.TitleAlignments;
using FluentValidation;

namespace AuditNow.Core.Validators.TitleAlignments;

public class CreateTitleAlignmentRequestValidator : AbstractValidator<CreateTitleAlignmentRequest>
{
    public CreateTitleAlignmentRequestValidator()
    {
    }
}
