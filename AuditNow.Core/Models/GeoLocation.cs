using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class GeoLocation
{
    [Key]
    public int LocationID { get; set; }
    [Required]
    [MaxLength(50)]
    public string Location { get; set; } = string.Empty;
    public int? ParentLocationID { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string UpdatedBy { get; set; } = string.Empty;
    [Required]
    public bool Active { get; set; }
    [Required]
    public Guid ReplID { get; set; }
}
 