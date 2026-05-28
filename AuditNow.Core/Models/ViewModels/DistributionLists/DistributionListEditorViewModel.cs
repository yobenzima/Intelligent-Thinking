using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.DistributionLists;

/// <summary>
/// Wrapper ViewModel for the distribution list editor partial view
/// </summary>
public class DistributionListEditorViewModel
{
    public EditorMode Mode { get; init; }
    
    // For View and Edit modes
    public DistributionListResponse? Response { get; init; }
    
    // For Create mode
    public CreateDistributionListRequest? CreateRequest { get; init; }
    
    // For Edit mode
    public UpdateDistributionListRequest? UpdateRequest { get; init; }
    
    // Convenience properties
    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;
    
    public int DistributionListID => Response?.DistributionListID ?? UpdateRequest?.DistributionListID ?? 0;
    public string DistributionListName => Response?.DistributionListName ?? UpdateRequest?.DistributionListName ?? CreateRequest?.DistributionListName ?? string.Empty;
    public string? Description => Response?.Description ?? UpdateRequest?.Description ?? CreateRequest?.Description;
    public bool Active => Response?.Active ?? UpdateRequest?.Active ?? true;
    public DateTime? LastUpdated => Response?.LastUpdated;
    public string? UpdatedBy => Response?.UpdatedBy;
    
    // Factory methods for clean instantiation
    public static DistributionListEditorViewModel ForView(DistributionListResponse response) =>
        new() { Mode = EditorMode.View, Response = response };
    
    public static DistributionListEditorViewModel ForEdit(DistributionListResponse response) =>
        new() 
        { 
            Mode = EditorMode.Edit, 
            Response = response,
            UpdateRequest = new UpdateDistributionListRequest
            {
                DistributionListID = response.DistributionListID,
                DistributionListName = response.DistributionListName,
                Description = response.Description,
                Active = response.Active
            }
        };
    
    public static DistributionListEditorViewModel ForCreate() =>
        new() 
        { 
            Mode = EditorMode.Create,
            CreateRequest = new CreateDistributionListRequest()
        };
}