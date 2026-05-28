using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class ToolTipTexts : BaseEntity
{
    [Required]
    public int field_id { get; set; }
    [Required]
    [MaxLength(50)]
    public string form_name { get; set; } 
    [Required]
    public int profile_id { get; set; }
    [Required]
    [MaxLength(50)]
    public string field_name { get; set; } 
    [Required]
    [MaxLength(8000)]
    public string field_tooltiptext { get; set; } 
    public string? ttt_updated { get; set; }
    [MaxLength(50)]
    public string? updated_by { get; set; }
}
 