using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class Custom_Form : BaseEntity
{
    [Required]
    public int form_custom_id { get; set; }
    [MaxLength(50)]
    public string? form_name { get; set; }
    public int? profile_id { get; set; }
    [Required]
    [MaxLength(250)]
    public string form_caption { get; set; } 
    [Required]
    public int form_height { get; set; }
    [Required]
    public int form_width { get; set; }
    public int? form_backcolour { get; set; }
    public string? form_custom_updated { get; set; }
    [MaxLength(50)]
    public string? updated_by { get; set; }
}
 