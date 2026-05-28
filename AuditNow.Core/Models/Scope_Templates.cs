using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class Scope_Templates
{
    [Required]
    public int template_id { get; set; }
    [Required]
    [MaxLength(100)]
    public string? template_name { get; set; } 
    [Required]
    public Guid template_config_id { get; set; }
    [Required]
    public string? template_description { get; set; } 
}
 