using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AuditNow.Core.Models.ViewModels.Paragraphs;

public class ParagraphResponse
{
    public int ParagraphID { get; set; }
    public int SubSectionID { get; set; }
    public string? ParagraphNumber { get; set; }
    public string? ParagraphTitle { get; set; }
    public string? ParagraphName { get; set; }
    public string? TitleFont { get; set; }
    public int TitleFontSize { get; set; }
    public bool TitleFontBold { get; set; }
    public bool TitleFontItalic { get; set; }
    public bool TitleFontUnderlined { get; set; }
    public int? TotalParagraphScore { get; set; }
    public int OrderWithinSubSection { get; set; }
    public string? Author { get; set; }
    public bool Approved { get; set; }
    public int? ApprovedID { get; set; }
    public DateTime? DateApproved { get; set; }
    public DateTime LastUpdated { get; set; }
    public string? UpdatedBy { get; set; }
    public bool Active { get; set; }
    public ICollection<Clause> Clauses { get; init; } = new List<Clause>();
}
