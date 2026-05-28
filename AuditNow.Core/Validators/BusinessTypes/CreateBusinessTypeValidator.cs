using AuditNow.Core.Models.ViewModels.BusinessTypes;

using FluentValidation;

using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.Core.Validators.BusinessTypes;

public class CreateBusinessTypeValidator : AbstractValidator<CreateBusinessTypeRequest>
{
    public CreateBusinessTypeValidator()
    {
        RuleFor(x => x.BusinessTypeName)
            .NotEmpty().WithMessage("Business type name is required.")
            .MaximumLength(100).WithMessage("Business type name cannot exceed 100 characters.");
    }
}