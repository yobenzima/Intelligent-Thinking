using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditNow.Core.Models;

public class QuestionCategory
{
    [Key]
    public int QuestionCategoryID { get; set; }
    [Required]
    [MaxLength(50)]
    [Column("QuestionCategory")]
    public string QuestionCategoryName { get; set; } 
    public int? ParentCategoryID { get; set; }
    public decimal? Passmark { get; set; }
    [MaxLength(8000)]
    public string? Comments { get; set; }
    public int? RiskPriorityTypeID { get; set; }
    public int? RiskID { get; set; }
    public int? Priority { get; set; }
    public int? ImpactLevel { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
    [Required]
    public Guid ReplID { get; set; }
}
 