using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class scope_config : BaseEntity
{
    [Required]
    public Guid config_id { get; set; }
    [Required]
    public string config_data { get; set; } 
    [MaxLength(1)]
    public string? scope_status { get; set; }
}
 