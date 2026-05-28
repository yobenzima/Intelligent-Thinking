using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditNow.Core.Models;

public class IncidentTitle
{
    [Key]
    public int IncidentTitleID { get; set; }
    [Required]
    [MaxLength(100)]
    [Column("IncidentTitle")]
    public string IncidentTitleName { get; set; } 
    [MaxLength(1000)]
    public string? Description { get; set; }
    public bool? IsOther { get; set; }
    public bool? IsiThNkActionIncident { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
}
 