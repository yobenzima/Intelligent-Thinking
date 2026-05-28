using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditNow.Core.Models;

public class Priority
{
    [Key]
    public int PriorityID { get; set; }
    [Required]
    [MaxLength(100)]
    [Column("Priority")]
    public string? PriorityName { get; set; }
    [MaxLength(100)]
    public string? Description { get; set; }
    [Required]
    public long TimeToEscalate { get; set; }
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
 