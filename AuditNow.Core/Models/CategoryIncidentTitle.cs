using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class CategoryIncidentTitle
{
    [Key]
    public int CategoryIncidentTitleID { get; set; }
    [Required]
    public int CategoryID { get; set; }
    [Required]
    public int IncidentTitleID { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string UpdatedBy { get; set; }
    [Required]
    public bool Active { get; set; }
}
 