using AuditNow.Core.Models.ViewModels.ProductGroups;
using FluentValidation;

namespace AuditNow.Core.Validators.ProductGroups;

public class CreateProductGroupRequestValidator : AbstractValidator<CreateProductGroupRequest>
{
    public CreateProductGroupRequestValidator()
    {
    }
}
