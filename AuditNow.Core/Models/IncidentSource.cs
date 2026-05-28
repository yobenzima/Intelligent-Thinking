using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditNow.Core.Models;

public class IncidentSource
{
    [Key]
    public int IncidentSourceID { get; set; }
    public bool? ManageNowIncidentSource { get; set; }
    [Required]
    [MaxLength(50)]
    [Column("IncidentSource")]
    public string? IncidentSourceName { get; set; } 
    [MaxLength(100)]
    public string? Comments { get; set; }
    [Required]
    [MaxLength(50)]
    public string? UpdatedBy { get; set; } 
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    public bool Active { get; set; }
}
 