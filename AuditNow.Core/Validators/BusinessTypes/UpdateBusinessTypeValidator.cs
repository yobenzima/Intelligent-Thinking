using AuditNow.Core.Models.ViewModels.BusinessTypes;

using FluentValidation;

using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.Core.Validators.BusinessTypes;

public class UpdateBusinessTypeValidator : AbstractValidator<UpdateBusinessTypeRequest>
{
    public UpdateBusinessTypeValidator()
    {
        RuleFor(x => x.BusinessTypeID)
            .GreaterThan(0).WithMessage("Business type ID must be greater than 0.");
        RuleFor(x => x.BusinessTypeName)
            .NotEmpty().WithMessage("Business type name is required.")
            .MaximumLength(100).WithMessage("Business type name cannot exceed 100 characters.");
    }
}
