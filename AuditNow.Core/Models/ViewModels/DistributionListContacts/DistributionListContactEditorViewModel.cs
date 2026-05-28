using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.DistributionListContacts;

/// <summary>
/// Wrapper ViewModel for the distribution list contact editor partial view
/// </summary>
public class DistributionListContactEditorViewModel
{
    public EditorMode Mode { get; init; }
    
    // For View and Edit modes
    public DistributionListContactResponse? Response { get; init; }
    
    // For Create mode
    public CreateDistributionListContactRequest? CreateRequest { get; init; }
    
    // For Edit mode
    public UpdateDistributionListContactRequest? UpdateRequest { get; init; }
    
    // Convenience properties
    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;
    
    public int DistributionListContactID => Response?.DistributionListContactID ?? UpdateRequest?.DistributionListContactID ?? 0;
    public int DistributionListID => Response?.DistributionListID ?? UpdateRequest?.DistributionListID ?? CreateRequest?.DistributionListID ?? 0;
    public int? ContactID => Response?.ContactID ?? UpdateRequest?.ContactID ?? CreateRequest?.ContactID;
    public int? UserID => Response?.UserID ?? UpdateRequest?.UserID ?? CreateRequest?.UserID;
    public bool Active => Response?.Active ?? UpdateRequest?.Active ?? true;
    public DateTime? LastUpdated => Response?.LastUpdated;
    public string? UpdatedBy => Response?.UpdatedBy;
    
    // Factory methods for clean instantiation
    public static DistributionListContactEditorViewModel ForView(DistributionListContactResponse response) =>
        new() { Mode = EditorMode.View, Response = response };
    
    public static DistributionListContactEditorViewModel ForEdit(DistributionListContactResponse response) =>
        new() 
        { 
            Mode = EditorMode.Edit, 
            Response = response,
            UpdateRequest = new UpdateDistributionListContactRequest
            {
                DistributionListContactID = response.DistributionListContactID,
                DistributionListID = response.DistributionListID,
                ContactID = response.ContactID,
                UserID = response.UserID,
                Active = response.Active
            }
        };
    
    public static DistributionListContactEditorViewModel ForCreate() =>
        new() 
        { 
            Mode = EditorMode.Create,
            CreateRequest = new CreateDistributionListContactRequest()
        };
}
