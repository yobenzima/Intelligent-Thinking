using AuditNow.Core.Models.ViewModels.DepartmentCategorys;
using FluentValidation;

namespace AuditNow.Core.Validators.DepartmentCategorys;

public class CreateDepartmentCategoryRequestValidator : AbstractValidator<CreateDepartmentCategoryRequest>
{
    public CreateDepartmentCategoryRequestValidator()
    {
    }
}
