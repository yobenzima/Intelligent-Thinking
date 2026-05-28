using AuditNow.Core.Models.ViewModels.ProductGroups;
using FluentValidation;

namespace AuditNow.Core.Validators.ProductGroups;

public class UpdateProductGroupRequestValidator : AbstractValidator<UpdateProductGroupRequest>
{
    public UpdateProductGroupRequestValidator()
    {
    }
}
