using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core.Models.ViewModels.Sections;

public class SectionViewModel
{
    // parameterless ctor required by Activator/CreateInstance and model binder
    public SectionViewModel()
    {        
    }

    public SectionViewModel(int sectionID,
                            int auditID,
                            string sectionNumber,
                            string sectionTitle,
                            string font,
                            int fontSize,
                            bool fontBold,
                            bool fontItalic,
                            bool fontUnderline,
                            decimal fontColour,
                            string textAlignment,
                            int? totalSectionScore,
                            int? totalNoQuestions,
                            int? expectedDuration,
                            int orderWithinAudit,
                            decimal? passmark,
                            bool isPassMarkPercent,
                            bool isPassCritical,
                            bool isOptional,
                            bool isExcludeFromScoring,
                            bool optionalCommentsMandatory,
                            decimal? sectionWeight,
                            string? author,
                            bool? approved,
                            int? approvedID,
                            int? auditImageID,
                            string? plotting,
                            DateTime? dateApproved,
                            DateTime lastUpdated,
                            string updatedBy,
                            bool active)
    {
        SectionID = sectionID;
        AuditID = auditID;
        SectionNumber = sectionNumber;
        SectionTitle = sectionTitle;
        Font = font;
        FontSize = fontSize;
        FontBold = fontBold;
        FontItalic = fontItalic;
        FontUnderline = fontUnderline;
        FontColour = fontColour;
        TextAlignment = textAlignment;
        TotalSectionScore = totalSectionScore;
        TotalNoQuestions = totalNoQuestions;
        ExpectedDuration = expectedDuration;
        OrderWithinAudit = orderWithinAudit;
        Passmark = passmark;
        IsPassMarkPercent = isPassMarkPercent;
        IsPassCritical = isPassCritical;
        IsOptional = isOptional;
        IsExcludeFromScoring = isExcludeFromScoring;
        OptionalCommentsMandatory = optionalCommentsMandatory;
        SectionWeight = sectionWeight;
        Author = author;
        Approved = approved;
        ApprovedID = approvedID;
        AuditImageID = auditImageID;
        Plotting = plotting;
        DateApproved = dateApproved;
        LastUpdated = lastUpdated;
        UpdatedBy = updatedBy;
        Active = active;
    }

    public ICollection<SubSection> SubSections { get; init; } = new List<SubSection>();

    // Create constructor with all properties
    [Key]
    public int SectionID { get; set; }
    public int AuditID { get; set; }
    public string SectionNumber { get; set; } 
    public string SectionTitle { get; set; } 
    public string Font { get; set; } 
    public int FontSize { get; set; }
    public bool FontBold { get; set; }
    public bool FontItalic { get; set; }
    public bool FontUnderline { get; set; }
    public decimal FontColour { get; set; }
    public string TextAlignment { get; set; } 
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
    public string UpdatedBy { get; set; } 
    public bool Active { get; set; }
    public int ReplID { get; set; }
}
