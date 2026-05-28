using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class Form : BaseEntity
{
    [Required]
    [MaxLength(50)]
    public string form_name { get; set; } 
    public string? form_date { get; set; }
    [MaxLength(50)]
    public string? updated_by { get; set; }
}
 