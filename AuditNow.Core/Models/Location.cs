using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditNow.Core.Models;

public class Location
{
    [Key]
    public int LocationID { get; set; }
    [Required]
    public int SiteID { get; set; }
    [Required]
    [MaxLength(50)]
    [Column("Location")]
    public string? LocationName { get; set; } 
    public int? ParentLocationId { get; set; }
    public int? OrderBy { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string? UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
    [Required]
    public Guid ReplID { get; set; }
}
 