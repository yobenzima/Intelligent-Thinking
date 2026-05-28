using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class schema_info : BaseEntity
{
    [Required]
    public int schema_major_version { get; set; }
    [Required]
    public int schema_minor_version { get; set; }
    [Required]
    [MaxLength(100)]
    public string schema_extended_info { get; set; } 
}
 