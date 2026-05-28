using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class HandheldProfileSetting : BaseEntity
{
    [Required]
    public int HandheldProfileSettingID { get; set; }
    [Required]
    public int HandheldProfileID { get; set; }
    [Required]
    public int HandheldSettingID { get; set; }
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
 