using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditNow.Core.Models;

public class ReportSetting
{
    [Key]
    public int ReportSettingID { get; set; }
    [Required]
    [MaxLength(100)]
    [Column("ReportSetting")]
    public string? ReportSettingName { get; set; }
    [MaxLength(500)]
    public string? Description { get; set; }
    public bool? IsValue { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string? UpdatedBy { get; set; }
    [Required]
    public bool Active { get; set; }
}
 