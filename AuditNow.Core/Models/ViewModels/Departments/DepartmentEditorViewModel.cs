using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.Departments;

/// <summary>
/// Wrapper ViewModel for the department editor partial view
/// </summary>
public class DepartmentEditorViewModel
{
    public EditorMode Mode { get; init; }
    
    public DepartmentResponse? Response { get; init; }
    public CreateDepartmentRequest? CreateRequest { get; init; }
    public UpdateDepartmentRequest? UpdateRequest { get; init; }
    
    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;
    
    public int DepartmentID => Response?.DepartmentID ?? UpdateRequest?.DepartmentID ?? 0;
    public int? ParentDepartmentID => Response?.ParentDepartmentID ?? UpdateRequest?.ParentDepartmentID ?? CreateRequest?.ParentDepartmentID;
    public string DepartmentName => Response?.DepartmentName ?? UpdateRequest?.DepartmentName ?? CreateRequest?.DepartmentName ?? string.Empty;
    public int SiteID => Response?.SiteID ?? UpdateRequest?.SiteID ?? CreateRequest?.SiteID ?? 0;
    public string? Comments => Response?.Comments ?? UpdateRequest?.Comments ?? CreateRequest?.Comments;
    public bool Active => Response?.Active ?? UpdateRequest?.Active ?? true;
    public DateTime? LastUpdated => Response?.LastUpdated;
    public string? UpdatedBy => Response?.UpdatedBy;
    
    public static DepartmentEditorViewModel ForView(DepartmentResponse response) =>
        new() { Mode = EditorMode.View, Response = response };
    
    public static DepartmentEditorViewModel ForEdit(DepartmentResponse response) =>
        new() 
        { 
            Mode = EditorMode.Edit, 
            Response = response,
            UpdateRequest = new UpdateDepartmentRequest
            {
                DepartmentID = response.DepartmentID,
                ParentDepartmentID = response.ParentDepartmentID,
                DepartmentName = response.DepartmentName,
                SiteID = response.SiteID,
                Comments = response.Comments,
                Active = response.Active
            }
        };
    
    public static DepartmentEditorViewModel ForCreate() =>
        new() { Mode = EditorMode.Create, CreateRequest = new CreateDepartmentRequest() };
}
