using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class DepartmentCategoryContact
{
    [Key]
    public int DepartmentCategoryContactID { get; set; }
    [Required]
    public int DepartmentCategoryID { get; set; }
    public int? ContactID { get; set; }
    public int? UserID { get; set; }
    [Required]
    public int OrderBy { get; set; }
    [Required]
    [MaxLength(50)]
    public string? UpdatedBy { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    public bool Active { get; set; }
}
 