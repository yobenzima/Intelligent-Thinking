using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.NonConformanceTypes;

public class NonConformanceTypeEditorViewModel
{
    public EditorMode Mode { get; init; }
    public NonConformanceTypeResponse? Response { get; init; }
    public CreateNonConformanceTypeRequest? CreateRequest { get; init; }
    public UpdateNonConformanceTypeRequest? UpdateRequest { get; init; }

    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;

    public int NonConformanceTypeID => Response?.NonConformanceTypeID ?? UpdateRequest?.NonConformanceTypeID ?? 0;
    public string NonConformanceTypeName => Response?.NonConformanceTypeName ?? UpdateRequest?.NonConformanceTypeName ?? CreateRequest?.NonConformanceTypeName ?? string.Empty;
    public int? DefaultPercentageMarkDown => Response?.DefaultPercentageMarkDown ?? UpdateRequest?.DefaultPercentageMarkDown ?? CreateRequest?.DefaultPercentageMarkDown;
    public string NonConAbbreviation => Response?.NonConAbbreviation ?? UpdateRequest?.NonConAbbreviation ?? CreateRequest?.NonConAbbreviation ?? string.Empty;
    public string? Description => Response?.Description ?? UpdateRequest?.Description ?? CreateRequest?.Description;
    public bool? RequiresMarkDown => Response?.RequiresMarkDown ?? UpdateRequest?.RequiresMarkDown ?? CreateRequest?.RequiresMarkDown;
    public bool Active => Response?.Active ?? UpdateRequest?.Active ?? true;
    public DateTime? LastUpdated => Response?.LastUpdated;
    public string? UpdatedBy => Response?.UpdatedBy;

    public static NonConformanceTypeEditorViewModel ForView(NonConformanceTypeResponse response) =>
        new() { Mode = EditorMode.View, Response = response };

    public static NonConformanceTypeEditorViewModel ForEdit(NonConformanceTypeResponse response) =>
        new()
        {
            Mode = EditorMode.Edit,
            Response = response,
            UpdateRequest = new UpdateNonConformanceTypeRequest
            {
                NonConformanceTypeID = response.NonConformanceTypeID,
                NonConformanceTypeName = response.NonConformanceTypeName,
                DefaultPercentageMarkDown = response.DefaultPercentageMarkDown,
                NonConAbbreviation = response.NonConAbbreviation,
                Description = response.Description,
                RequiresMarkDown = response.RequiresMarkDown,
                Active = response.Active
            }
        };

    public static NonConformanceTypeEditorViewModel ForCreate() =>
        new() { Mode = EditorMode.Create, CreateRequest = new CreateNonConformanceTypeRequest() };
}
