using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class SysDiagrams : BaseEntity
{
    [Required]
    [MaxLength(128)]
    public string name { get; set; } 
    [Required]
    public int principal_id { get; set; }
    [Required]
    public int diagram_id { get; set; }
    public int? version { get; set; }
    public string? definition { get; set; }
}
 