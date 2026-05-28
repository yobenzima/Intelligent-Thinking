using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models.ViewModels.Locations;

public record LocationResponse
{
    public int LocationID { get; init; }
    
    public int SiteID { get; init; }
    
    [Required]
    [MaxLength(50)]
    [Display(Name = "Location Name")]
    public string? LocationName { get; init; }
    
    [Display(Name = "Parent Location")]
    public int? ParentLocationId { get; init; }
    
    [Display(Name = "Order")]
    public int? OrderBy { get; init; }
    
    [Display(Name = "Last Updated")]
    public DateTime LastUpdated { get; init; }
    
    [Display(Name = "Updated By")]
    [MaxLength(25)]
    public string? UpdatedBy { get; init; }
    
    [Display(Name = "Active")]
    public bool Active { get; init; }
    
    public Guid ReplID { get; init; }
}
