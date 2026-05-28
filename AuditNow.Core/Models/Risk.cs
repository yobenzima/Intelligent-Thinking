using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditNow.Core.Models;

public class Risk
{
    [Key]
    public int RiskID { get; set; }
    [Required]
    [MaxLength(100)]
    [Column("Risk")]
    public string? RiskName { get; set; } 
    [MaxLength(100)]
    public string? Description { get; set; }
    [Required]
    public int RiskPriorityTypeID { get; set; }
    [Required]
    public int OrderBy { get; set; }
    [Required]
    [MaxLength(50)]
    public string? UpdatedBy { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    public bool Active { get; set; }
}
 