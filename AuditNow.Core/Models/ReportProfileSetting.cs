using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class ReportProfileSetting
{
    [Key]
    public int ReportProfileSettingID { get; set; }
    [Required]
    public int ReportProfileID { get; set; }
    [Required]
    public int ReportSettingID { get; set; }
    [MaxLength(100)]
    public string? Value { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
}
 