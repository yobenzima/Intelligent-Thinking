using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.ResponsiblePersons;

/// <summary>
/// Wrapper ViewModel for the responsible person editor partial view
/// </summary>
public class ResponsiblePersonEditorViewModel
{
    public EditorMode Mode { get; init; }
    
    public ResponsiblePersonResponse? Response { get; init; }
    public CreateResponsiblePersonRequest? CreateRequest { get; init; }
    public UpdateResponsiblePersonRequest? UpdateRequest { get; init; }
    
    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;
    
    public int ResponsiblePersonID => Response?.ResponsiblePersonID ?? UpdateRequest?.ResponsiblePersonID ?? 0;
    public string ResponsiblePersonName => Response?.ResponsiblePersonName ?? UpdateRequest?.ResponsiblePersonName ?? CreateRequest?.ResponsiblePersonName ?? string.Empty;
    public string? Comments => Response?.Comments ?? UpdateRequest?.Comments ?? CreateRequest?.Comments;
    public bool Active => Response?.Active ?? UpdateRequest?.Active ?? true;
    public DateTime? LastUpdated => Response?.LastUpdated;
    public string? UpdatedBy => Response?.UpdatedBy;
    public Guid? ReplID => Response?.ReplID;
    
    public static ResponsiblePersonEditorViewModel ForView(ResponsiblePersonResponse response) =>
        new() { Mode = EditorMode.View, Response = response };
    
    public static ResponsiblePersonEditorViewModel ForEdit(ResponsiblePersonResponse response) =>
        new() 
        { 
            Mode = EditorMode.Edit, 
            Response = response,
            UpdateRequest = new UpdateResponsiblePersonRequest
            {
                ResponsiblePersonID = response.ResponsiblePersonID,
                ResponsiblePersonName = response.ResponsiblePersonName,
                Comments = response.Comments,
                Active = response.Active
            }
        };
    
    public static ResponsiblePersonEditorViewModel ForCreate() =>
        new() { Mode = EditorMode.Create, CreateRequest = new CreateResponsiblePersonRequest() };
}
