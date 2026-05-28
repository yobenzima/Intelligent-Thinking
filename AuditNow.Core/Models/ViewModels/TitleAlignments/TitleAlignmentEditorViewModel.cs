using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.TitleAlignments;

public class TitleAlignmentEditorViewModel
{
    public EditorMode Mode { get; init; }

    public TitleAlignmentResponse? Response { get; init; }
    public CreateTitleAlignmentRequest? CreateRequest { get; init; }
    public UpdateTitleAlignmentRequest? UpdateRequest { get; init; }

    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;

    public static TitleAlignmentEditorViewModel ForView(TitleAlignmentResponse response) =>
        new() { Mode = EditorMode.View, Response = response };

    public static TitleAlignmentEditorViewModel ForEdit(TitleAlignmentResponse response) =>
        new()
        {
            Mode = EditorMode.Edit,
            Response = response,
            UpdateRequest = new UpdateTitleAlignmentRequest
            {
                Id = response.Id,
                Name = response.Name,
                Description = response.Description,
                Active = response.Active
            }
        };

    public static TitleAlignmentEditorViewModel ForCreate() =>
        new() { Mode = EditorMode.Create, CreateRequest = new CreateTitleAlignmentRequest() };
}
