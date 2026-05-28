using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class DepartmentCategory
{
    [Key]
    public int DepartmentCategoryID { get; set; }
    [Required]
    public int DepartmentID { get; set; }
    [Required]
    public int CategoryID { get; set; }
    [Required]
    [MaxLength(50)]
    public string? UpdatedBy { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    public bool Active { get; set; }
}
 