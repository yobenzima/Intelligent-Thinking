using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core.Models.ViewModels.Paragraphs;

public class ParagraphViewModel
{
    [Key]
    public int ParagraphID { get; set; }
    [Required]
    public int SubSectionID { get; set; }
    [Required]
    [MaxLength(12)]
    public string? ParagraphNumber { get; set; }
    [Required]
    [MaxLength(100)]
    public string? ParagraphTitle { get; set; }
    [MaxLength(8000)]
    [Column("Paragraph")]
    public string? ParagraphName { get; set; }
    [Required]
    [MaxLength(50)]
    public string? TitleFont { get; set; }
    [Required]
    public int TitleFontSize { get; set; }
    [Required]
    public bool TitleFontBold { get; set; }
    [Required]
    public bool TitleFontItalic { get; set; }
    [Required]
    public bool TitleFontUnderlined { get; set; }
    public int? TotalParagraphScore { get; set; }
    [Required]
    public int OrderWithinSubSection { get; set; }
    [MaxLength(50)]
    public string? Author { get; set; }
    [Required]
    public bool Approved { get; set; }
    public int? ApprovedID { get; set; }
    public DateTime? DateApproved { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string? UpdatedBy { get; set; }
    [Required]
    public bool Active { get; set; }
    public ICollection<Clause> Clauses { get; init; } = new List<Clause>();
}
