using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.Accounts;

public class AccountsEditorViewModel
{
    public EditorMode Mode { get; init; }

    public AccountsResponse? Response { get; init; }
    public CreateAccountsRequest? CreateRequest { get; init; }
    public UpdateAccountsRequest? UpdateRequest { get; init; }

    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;

    public static AccountsEditorViewModel ForView(AccountsResponse response) =>
        new() { Mode = EditorMode.View, Response = response };

    public static AccountsEditorViewModel ForEdit(AccountsResponse response) =>
        new()
        {
            Mode = EditorMode.Edit,
            Response = response,
            UpdateRequest = new UpdateAccountsRequest
            {
                Id = response.Id,
                Name = response.Name,
                Description = response.Description,
                Active = response.Active
            }
        };

    public static AccountsEditorViewModel ForCreate() =>
        new() { Mode = EditorMode.Create, CreateRequest = new CreateAccountsRequest() };
}
