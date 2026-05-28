using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class Scope_Parameters
{
    [Key]
    [MaxLength(100)]
    public string? sync_scope_name { get; set; }
    [Required]
    public string? parameter_data { get; set; }
}
 