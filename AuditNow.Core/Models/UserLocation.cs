using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class UserLocation : BaseEntity
{
    [Required]
    public int UserLocationID { get; set; }
    [Required]
    public int UserID { get; set; }
    [Required]
    public int GeoLocationID { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
    [Required]
    public Guid ReplID { get; set; }
}
 