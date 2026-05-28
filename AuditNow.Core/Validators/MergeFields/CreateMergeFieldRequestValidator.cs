using AuditNow.Core.Common;
using AuditNow.Core.Models.ViewModels.MergeFields;

using FluentValidation;

namespace AuditNow.Core.Validators.MergeFields;

public class CreateMergeFieldRequestValidator : AbstractValidator<CreateMergeFieldRequest>
{
    public CreateMergeFieldRequestValidator()
    {
        RuleFor(x => x.MergeFieldName)
            .NotEmpty()
            .WithMessage("Merge field name is required")
            .MaximumLength(50)
            .WithMessage("Merge field name cannot exceed 50 characters");
        RuleFor(x => x.Table)
            .NotEmpty()
            .WithMessage("Table name is required")
            .MaximumLength(50)
            .WithMessage("Table name cannot exceed 50 characters");
        RuleFor(x => x.Field)
            .NotEmpty()
            .WithMessage("Field name is required")
            .MaximumLength(50)
            .WithMessage("Field name cannot exceed 50 characters");
        RuleFor(x => x.Query)
            .MaximumLength(FieldLengths.LongText)
            .WithMessage($"Query cannot exceed {FieldLengths.LongText} characters");
    }
}
