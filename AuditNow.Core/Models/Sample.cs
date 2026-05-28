using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditNow.Core.Models;

public class Sample
{
    [Key]
    public int SampleID { get; set; }
    [Required]
    [MaxLength(100)]
    [Column("Sample")]
    public string? SampleName { get; set; }
    [Required]
    public int OrderBy { get; set; }
    [Required]
    public int SampleTypeID { get; set; }
    [Required]
    public int SampleGroupID { get; set; }
    public int? QuestionCategoryID { get; set; }
    public int? RiskPriorityTypeID { get; set; }
    public int? RiskID { get; set; }
    public int? PriorityID { get; set; }
    public int? ImpactLevel { get; set; }
    [Required]
    public bool IsOptional { get; set; }
    [Required]
    public bool IsOptionalCommentsMandatory { get; set; }
    [MaxLength(300)]
    public string? Comments { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(50)]
    public string? UpdatedBy { get; set; }
    [Required]
    public bool Active { get; set; }
    [Required]
    public Guid ReplID { get; set; }
}
 