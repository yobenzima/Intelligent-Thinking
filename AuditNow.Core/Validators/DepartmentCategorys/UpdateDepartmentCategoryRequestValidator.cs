using AuditNow.Core.Models.ViewModels.DepartmentCategorys;
using FluentValidation;

namespace AuditNow.Core.Validators.DepartmentCategorys;

public class UpdateDepartmentCategoryRequestValidator : AbstractValidator<UpdateDepartmentCategoryRequest>
{
    public UpdateDepartmentCategoryRequestValidator()
    {
    }
}
