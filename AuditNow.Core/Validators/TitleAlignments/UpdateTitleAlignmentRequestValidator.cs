using AuditNow.Core.Models.ViewModels.TitleAlignments;
using FluentValidation;

namespace AuditNow.Core.Validators.TitleAlignments;

public class UpdateTitleAlignmentRequestValidator : AbstractValidator<UpdateTitleAlignmentRequest>
{
    public UpdateTitleAlignmentRequestValidator()
    {
    }
}
