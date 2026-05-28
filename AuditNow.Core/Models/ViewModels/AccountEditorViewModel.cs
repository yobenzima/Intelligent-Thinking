using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels;

public class AccountEditorViewModel
{
    public EditorMode Mode { get; init; }
    public AccountsViewModel Model { get; init; } = new();

    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;

    public static AccountEditorViewModel ForCreate(string updatedBy) => new()
    {
        Mode = EditorMode.Create,
        Model = new AccountsViewModel
        {
            LastUpdated = DateTime.Now,
            UpdatedBy = updatedBy,
            Active = true,
            Address1 = string.Empty,
            Address2 = string.Empty
        }
    };

    public static AccountEditorViewModel ForEdit(AccountsViewModel model) => new()
    {
        Mode = EditorMode.Edit,
        Model = model
    };

    public static AccountEditorViewModel ForView(AccountsViewModel model) => new()
    {
        Mode = EditorMode.View,
        Model = model
    };
}
