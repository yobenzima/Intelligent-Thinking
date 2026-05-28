using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditNow.Core.Models;

public class ReportProfile
{
    [Key]
    public int ReportProfileID { get; set; }
    [Required]
    [MaxLength(500)]
    [Column("ReportProfile")]
    public string? ReportProfileName { get; set; }
    [MaxLength(1000)]
    public string? Description { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string? UpdatedBy { get; set; }
    [Required]
    public bool Active { get; set; }
}
 