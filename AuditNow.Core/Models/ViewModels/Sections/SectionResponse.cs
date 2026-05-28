using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AuditNow.Core.Models.ViewModels.Sections;

public class SectionResponse
{
    public int SectionID { get; set; }
    public int AuditID { get; set; }
    public string SectionNumber { get; set; } = string.Empty;
    public string SectionTitle { get; set; } = string.Empty;
    public string Font { get; set; } = string.Empty;
    public int FontSize { get; set; }
    public bool FontBold { get; set; }
    public bool FontItalic { get; set; }
    public bool FontUnderline { get; set; }
    public decimal FontColour { get; set; }
    public string TextAlignment { get; set; } = string.Empty;
    public int? TotalSectionScore { get; set; }
    public int? TotalNoQuestions { get; set; }
    public int? ExpectedDuration { get; set; }
    public int OrderWithinAudit { get; set; }
    public decimal? Passmark { get; set; }
    public bool IsPassMarkPercent { get; set; }
    public bool IsPassCritical { get; set; }
    public bool IsOptional { get; set; }
    public bool IsExcludeFromScoring { get; set; }
    public bool OptionalCommentsMandatory { get; set; }
    public decimal? SectionWeight { get; set; }
    public string? Author { get; set; }
    public bool? Approved { get; set; }
    public int? ApprovedID { get; set; }
    public int? AuditImageID { get; set; }
    public string? Plotting { get; set; }
    public DateTime? DateApproved { get; set; }
    public DateTime LastUpdated { get; set; }
    public string UpdatedBy { get; set; } = string.Empty;
    public bool Active { get; set; }
    public int ReplID { get; set; }
}
