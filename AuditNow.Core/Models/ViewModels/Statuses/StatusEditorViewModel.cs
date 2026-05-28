using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.Statuses;

/// <summary>
/// Wrapper ViewModel for the status editor partial view
/// </summary>
public class StatusEditorViewModel
{
    public EditorMode Mode { get; init; }
    
    public StatusResponse? Response { get; init; }
    public CreateStatusRequest? CreateRequest { get; init; }
    public UpdateStatusRequest? UpdateRequest { get; init; }
    
    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;
    
    public int StatusID => Response?.StatusID ?? UpdateRequest?.StatusID ?? 0;
    public string StatusName => Response?.StatusName ?? UpdateRequest?.StatusName ?? CreateRequest?.StatusName ?? string.Empty;
    public string Colour => Response?.Colour ?? UpdateRequest?.Colour ?? CreateRequest?.Colour ?? string.Empty;
    public bool IsOpen => Response?.IsOpen ?? UpdateRequest?.IsOpen ?? CreateRequest?.IsOpen ?? false;
    public bool IsClosed => Response?.IsClosed ?? UpdateRequest?.IsClosed ?? CreateRequest?.IsClosed ?? false;
    public bool IsPendingClosure => Response?.IsPendingClosure ?? UpdateRequest?.IsPendingClosure ?? CreateRequest?.IsPendingClosure ?? false;
    public string? Comments => Response?.Comments ?? UpdateRequest?.Comments ?? CreateRequest?.Comments;
    public bool Active => Response?.Active ?? UpdateRequest?.Active ?? true;
    public DateTime? LastUpdated => Response?.LastUpdated;
    public string? UpdatedBy => Response?.UpdatedBy;
    
    public static StatusEditorViewModel ForView(StatusResponse response) =>
        new() { Mode = EditorMode.View, Response = response };
    
    public static StatusEditorViewModel ForEdit(StatusResponse response) =>
        new() 
        { 
            Mode = EditorMode.Edit, 
            Response = response,
            UpdateRequest = new UpdateStatusRequest
            {
                StatusID = response.StatusID,
                StatusName = response.StatusName,
                Colour = response.Colour,
                IsOpen = response.IsOpen,
                IsClosed = response.IsClosed,
                IsPendingClosure = response.IsPendingClosure,
                Comments = response.Comments,
                Active = response.Active
            }
        };
    
    public static StatusEditorViewModel ForCreate() =>
        new() { Mode = EditorMode.Create, CreateRequest = new CreateStatusRequest() };
}
