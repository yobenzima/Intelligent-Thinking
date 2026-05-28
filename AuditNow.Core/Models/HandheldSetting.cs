using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditNow.Core.Models;

public class HandheldSetting
{
    [Key]
    public int HandheldSettingID { get; set; }
    [Required]
    [MaxLength(100)]
    [Column("HandheldSetting")]
    public string? HandheldSettingName { get; set; }
    [MaxLength(500)]
    public string? Description { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string? UpdatedBy { get; set; }
    [Required]
    public bool Active { get; set; }
    [Required]
    public Guid ReplID { get; set; }
}
 