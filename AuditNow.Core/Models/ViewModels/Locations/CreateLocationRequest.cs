using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models.ViewModels.Locations;

public record CreateLocationRequest
{
    [Required(ErrorMessage = "Site ID is required")]
    [Display(Name = "Site ID")]
    public int SiteID { get; init; }
    
    [Required(ErrorMessage = "Location Name is required")]
    [MaxLength(50, ErrorMessage = "Location Name cannot exceed 50 characters")]
    [Display(Name = "Location Name")]
    public string? LocationName { get; init; }
    
    [Display(Name = "Parent Location")]
    public int? ParentLocationId { get; init; }
    
    [Display(Name = "Order")]
    public int? OrderBy { get; init; }
}
