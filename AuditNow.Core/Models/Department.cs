using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditNow.Core.Models;

public class Department
{
    [Key]
    public int DepartmentID { get; set; }
    public int? ParentDepartmentID { get; set; }
    [Required]
    [MaxLength(75)]
    [Column("Department")]
    public string? DepartmentName { get; set; }
    [Required]
    public int SiteID { get; set; }
    [MaxLength(2000)]
    public string? Comments { get; set; }
    [Required]
    [MaxLength(50)]
    public string? UpdatedBy { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    public bool Active { get; set; }
}
 