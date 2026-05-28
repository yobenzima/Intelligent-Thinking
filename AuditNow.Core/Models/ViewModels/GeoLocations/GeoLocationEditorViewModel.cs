using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.GeoLocations;

/// <summary>
/// Wrapper ViewModel for the geo location editor partial view
/// </summary>
public class GeoLocationEditorViewModel
{
    public EditorMode Mode { get; init; }
    
    public GeoLocationResponse? Response { get; init; }
    public CreateGeoLocationRequest? CreateRequest { get; init; }
    public UpdateGeoLocationRequest? UpdateRequest { get; init; }
    
    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;
    
    public int LocationID => Response?.LocationID ?? UpdateRequest?.LocationID ?? 0;
    public string Location => Response?.Location ?? UpdateRequest?.Location ?? CreateRequest?.Location ?? string.Empty;
    public int? ParentLocationID => Response?.ParentLocationID ?? UpdateRequest?.ParentLocationID ?? CreateRequest?.ParentLocationID;
    public bool Active => Response?.Active ?? UpdateRequest?.Active ?? true;
    public DateTime? LastUpdated => Response?.LastUpdated;
    public string? UpdatedBy => Response?.UpdatedBy;
    public Guid? ReplID => Response?.ReplID;
    
    public static GeoLocationEditorViewModel ForView(GeoLocationResponse response) =>
        new() { Mode = EditorMode.View, Response = response };
    
    public static GeoLocationEditorViewModel ForEdit(GeoLocationResponse response) =>
        new() 
        { 
            Mode = EditorMode.Edit, 
            Response = response,
            UpdateRequest = new UpdateGeoLocationRequest
            {
                LocationID = response.LocationID,
                Location = response.Location,
                ParentLocationID = response.ParentLocationID,
                Active = response.Active
            }
        };
    
    public static GeoLocationEditorViewModel ForCreate() =>
        new() { Mode = EditorMode.Create, CreateRequest = new CreateGeoLocationRequest() };
}
