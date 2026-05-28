using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.RiskPrioritys;

public class RiskPriorityEditorViewModel
{
    public EditorMode Mode { get; init; }

    public RiskPriorityResponse? Response { get; init; }
    public CreateRiskPriorityRequest? CreateRequest { get; init; }
    public UpdateRiskPriorityRequest? UpdateRequest { get; init; }

    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;

    public static RiskPriorityEditorViewModel ForView(RiskPriorityResponse response) =>
        new() { Mode = EditorMode.View, Response = response };

    public static RiskPriorityEditorViewModel ForEdit(RiskPriorityResponse response) =>
        new()
        {
            Mode = EditorMode.Edit,
            Response = response,
            UpdateRequest = new UpdateRiskPriorityRequest
            {
                Id = response.Id,
                Name = response.Name,
                Description = response.Description,
                Active = response.Active
            }
        };

    public static RiskPriorityEditorViewModel ForCreate() =>
        new() { Mode = EditorMode.Create, CreateRequest = new CreateRiskPriorityRequest() };
}
