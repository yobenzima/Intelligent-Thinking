using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class SurveySections : BaseEntity
{
    [Required]
    public int SurveySectionID { get; set; }
    [Required]
    public int SurveyID { get; set; }
    [Required]
    [MaxLength(75)]
    public string SectionTitle { get; set; } 
    public int? SectionOrder { get; set; }
    [Required]
    public bool AllowComments { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string UpdatedBy { get; set; } 
    public bool? IsOptional { get; set; }
    [Required]
    public bool Active { get; set; }
    public string? SectionDesc { get; set; }
}
 