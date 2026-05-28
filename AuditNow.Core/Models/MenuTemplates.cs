using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class MenuTemplates
{
    [Key]
    public int MenuTemplateID { get; set; }
    [MaxLength(8000)]
    public string? MenuTemplate { get; set; }
    [MaxLength(100)]
    public string? TemplateFileName { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
}
 