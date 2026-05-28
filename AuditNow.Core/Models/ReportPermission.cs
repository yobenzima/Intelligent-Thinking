using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditNow.Core.Models;

public class ReportPermission
{
    [Key]
    public int ReportPermissionID { get; set; }
    [Required]
    [MaxLength(100)]
    [Column("ReportPermission")]
    public string? ReportPermissionName { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    public bool Active { get; set; }
}
 