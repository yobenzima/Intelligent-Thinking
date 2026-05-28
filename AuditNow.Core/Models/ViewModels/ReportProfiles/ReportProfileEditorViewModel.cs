using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.ReportProfiles;

public class ReportProfileEditorViewModel
{
    public EditorMode Mode { get; init; }

    public ReportProfileResponse? Response { get; init; }
    public CreateReportProfileRequest? CreateRequest { get; init; }
    public UpdateReportProfileRequest? UpdateRequest { get; init; }

    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;

    public static ReportProfileEditorViewModel ForView(ReportProfileResponse response) =>
        new() { Mode = EditorMode.View, Response = response };

    public static ReportProfileEditorViewModel ForEdit(ReportProfileResponse response) =>
        new()
        {
            Mode = EditorMode.Edit,
            Response = response,
            UpdateRequest = new UpdateReportProfileRequest
            {
                ReportProfileID = response.ReportProfileID,
                ReportProfileName = response.ReportProfileName,
                Description = response.Description,
                Active = response.Active
            }
        };

    public static ReportProfileEditorViewModel ForCreate() =>
        new() { Mode = EditorMode.Create, CreateRequest = new CreateReportProfileRequest() };
}
