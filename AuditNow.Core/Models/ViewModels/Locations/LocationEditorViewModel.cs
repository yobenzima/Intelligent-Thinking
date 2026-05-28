using AuditNow.Core.Common;
using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models.ViewModels.Locations;

public class LocationEditorViewModel
{
    public EditorMode Mode { get; set; }
    
    public int LocationID { get; set; }
    
    [Required(ErrorMessage = "Site ID is required")]
    [Display(Name = "Site ID")]
    public int SiteID { get; set; }
    
    [Required(ErrorMessage = "Location Name is required")]
    [MaxLength(50, ErrorMessage = "Location Name cannot exceed 50 characters")]
    [Display(Name = "Location Name")]
    public string? LocationName { get; set; }
    
    [Display(Name = "Parent Location")]
    public int? ParentLocationId { get; set; }
    
    [Display(Name = "Order")]
    public int? OrderBy { get; set; }
    
    [Display(Name = "Last Updated")]
    public DateTime? LastUpdated { get; set; }
    
    [Display(Name = "Updated By")]
    [MaxLength(25)]
    public string? UpdatedBy { get; set; }
    
    [Display(Name = "Active")]
    public bool Active { get; set; }
    
    public Guid ReplID { get; set; }
    
    // Convenience properties
    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;
    public string Title => Mode switch
    {
        EditorMode.View => "View Location",
        EditorMode.Edit => "Edit Location",
        EditorMode.Create => "Create Location",
        _ => "Location"
    };
    
    // Factory methods
    public static LocationEditorViewModel ForView(Location location)
    {
        return new LocationEditorViewModel
        {
            Mode = EditorMode.View,
            LocationID = location.LocationID,
            SiteID = location.SiteID,
            LocationName = location.LocationName,
            ParentLocationId = location.ParentLocationId,
            OrderBy = location.OrderBy,
            LastUpdated = location.LastUpdated,
            UpdatedBy = location.UpdatedBy,
            Active = location.Active,
            ReplID = location.ReplID
        };
    }
    
    public static LocationEditorViewModel ForEdit(Location location)
    {
        return new LocationEditorViewModel
        {
            Mode = EditorMode.Edit,
            LocationID = location.LocationID,
            SiteID = location.SiteID,
            LocationName = location.LocationName,
            ParentLocationId = location.ParentLocationId,
            OrderBy = location.OrderBy,
            LastUpdated = location.LastUpdated,
            UpdatedBy = location.UpdatedBy,
            Active = location.Active,
            ReplID = location.ReplID
        };
    }
    
    public static LocationEditorViewModel ForCreate()
    {
        return new LocationEditorViewModel
        {
            Mode = EditorMode.Create,
            Active = true,
            SiteID = 0,
            OrderBy = 0
        };
    }
    
    // Convert to CreateRequest
    public CreateLocationRequest ToCreateRequest()
    {
        return new CreateLocationRequest
        {
            SiteID = SiteID,
            LocationName = LocationName ?? string.Empty,
            ParentLocationId = ParentLocationId,
            OrderBy = OrderBy
        };
    }
    
    // Convert to UpdateRequest
    public UpdateLocationRequest ToUpdateRequest()
    {
        return new UpdateLocationRequest
        {
            LocationID = LocationID,
            SiteID = SiteID,
            LocationName = LocationName ?? string.Empty,
            ParentLocationId = ParentLocationId,
            OrderBy = OrderBy,
            Active = Active
        };
    }
}
