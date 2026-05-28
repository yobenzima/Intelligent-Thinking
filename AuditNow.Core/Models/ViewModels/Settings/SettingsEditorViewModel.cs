using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.Settings;

public class SettingsEditorViewModel
{
    public EditorMode Mode { get; init; }

    public SettingsResponse? Response { get; init; }
    public CreateSettingsRequest? CreateRequest { get; init; }
    public UpdateSettingsRequest? UpdateRequest { get; init; }

    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;

    public static SettingsEditorViewModel ForView(SettingsResponse response) =>
        new() { Mode = EditorMode.View, Response = response };

    public static SettingsEditorViewModel ForEdit(SettingsResponse response) =>
        new()
        {
            Mode = EditorMode.Edit,
            Response = response,
            UpdateRequest = new UpdateSettingsRequest
            {
                Id = response.Id,
                Name = response.Name,
                Description = response.Description,
                Active = response.Active
            }
        };

    public static SettingsEditorViewModel ForCreate() =>
        new() { Mode = EditorMode.Create, CreateRequest = new CreateSettingsRequest() };
}
