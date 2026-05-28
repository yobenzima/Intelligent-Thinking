using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core.Models.ViewModels.SubSections;

public class SubSectionViewModel
{
    [Key]
    public int SubSectionID { get; set; }
    public int SectionID { get; set; }
    public string? SubSectionNumber { get; set; } 
    public string? SubSectionTitle { get; set; } 
    public string? Font { get; set; } 
    public int FontSize { get; set; }
    public bool FontBold { get; set; }
    public bool FontItalic { get; set; }
    public bool FontUnderline { get; set; }
    public bool FontColour { get; set; }
    public string? TextAlignment { get; set; } 
    public int TotalSubSectionScore { get; set; }
    public int? TotalNoQuestions { get; set; }
    public int? ExpectedDuration { get; set; }
    public int? OrderWithinSection { get; set; }
    public decimal Passmark { get; set; }
    public bool? IsPassMarkPercent { get; set; }
    public bool IsPassCritical { get; set; }
    public bool IsOptional { get; set; }
    public bool IsExcludeFromScoring { get; set; }
    public bool OptionalCommentsMandatory { get; set; }
    public int? AuditImageID { get; set; }
    public string? Plotting { get; set; }
    public string? Author { get; set; }
    public bool? Approved { get; set; }
    public int? ApprovedID { get; set; }
    public DateTime? DateApproved { get; set; }
    public DateTime LastUpdated { get; set; }
    public string? UpdatedBy { get; set; } 
    public bool Active { get; set; }
    public Guid ReplID { get; set; }
    public ICollection<Paragraph> Paragraphs { get; init; } = new List<Paragraph>();
}
