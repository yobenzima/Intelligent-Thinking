using AuditNow.Core.Models.ViewModels;

using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class SubSection
{
    [Key]
    public int SubSectionID { get; set; }
    [Required]
    public int SectionID { get; set; }
    [Required]
    [MaxLength(12)]
    public string? SubSectionNumber { get; set; }
    [Required]
    [MaxLength(75)]
    public string? SubSectionTitle { get; set; }
    [Required]
    [MaxLength(50)]
    public string? Font { get; set; }
    [Required]
    public int FontSize { get; set; }
    [Required]
    public bool FontBold { get; set; }
    [Required]
    public bool FontItalic { get; set; }
    [Required]
    public bool FontUnderline { get; set; }
    [Required]
    public bool FontColour { get; set; }
    [Required]
    [MaxLength(12)]
    public string? TextAlignment { get; set; }
    [Required]
    public int TotalSubSectionScore { get; set; }
    public int? TotalNoQuestions { get; set; }
    public int? ExpectedDuration { get; set; }
    public int? OrderWithinSection { get; set; }
    [Required]
    public decimal Passmark { get; set; }
    public bool? IsPassMarkPercent { get; set; }
    [Required]
    public bool IsPassCritical { get; set; }
    [Required]
    public bool IsOptional { get; set; }
    [Required]
    public bool IsExcludeFromScoring { get; set; }
    [Required]
    public bool OptionalCommentsMandatory { get; set; }
    public int? AuditImageID { get; set; }
    [MaxLength(100)]
    public string? Plotting { get; set; }
    [MaxLength(50)]
    public string? Author { get; set; }
    public bool? Approved { get; set; }
    public int? ApprovedID { get; set; }
    public DateTime? DateApproved { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string? UpdatedBy { get; set; }
    [Required]
    public bool Active { get; set; }
    [Required]
    public Guid ReplID { get; set; }
    public ICollection<Paragraph> Paragraphs { get; init; } = new List<Paragraph>();
}
 