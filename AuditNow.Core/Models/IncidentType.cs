using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditNow.Core.Models;

public class IncidentType
{
    [Key]
    public int IncidentTypeID { get; set; }
    [Required]
    [MaxLength(200)]
    [Column("IncidentType")]
    public string? IncidentTypeName { get; set; } 
    [MaxLength(4000)]
    public string? Description { get; set; }
    [Required]
    public bool ManageNowIncidentSource { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string? UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
}
 