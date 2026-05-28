using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core.Models.ViewModels.Questions;

public class QuestionViewModel
{
    [Key]
    public int QuestionID { get; set; }
    public int? ParentQuestionID { get; set; }
    public int? LinkedQuestionID { get; set; }
    public int? ParentQuestionOptionID { get; set; }
    public int? SectionID { get; set; }
    public int? SubSectionID { get; set; }
    public int? ClauseID { get; set; }
    public int? SubClauseID { get; set; }
    public string? Question { get; set; }
    public string? QuestionNumber { get; set; }
    public string? QuestionStandard { get; set; }
    public int OriginalQuestionID { get; set; }
    public int QuestionOrder { get; set; }
    public int QuestionTotalScore { get; set; }
    public int QuestionTypeID { get; set; }
    public int QuestionCategoryID { get; set; }
    public int? UnitTypeID { get; set; }
    public bool ShowSelectedReccommendations { get; set; }
    public bool? IsMultiResult { get; set; }
    public bool? IsMultiComment { get; set; }
    public bool AlowComments { get; set; }
    public bool IsOptional { get; set; }
    public bool OptionalCommentsMandatory { get; set; }
    public bool TakePhotoGraph { get; set; }
    public bool RecordNotes { get; set; }
    public bool AllowActions { get; set; }
    public bool? IsAutomated { get; set; }
    public bool? IsConsequential { get; set; }
    public string? AuditNotes { get; set; }
    public bool Approved { get; set; }
    public int? ApprovedID { get; set; }
    public DateTime? DateApproved { get; set; }
    public int? RiskPriorityTypeID { get; set; }
    public int? RiskID { get; set; }
    public int? Priority { get; set; }
    public int? ImpactLevel { get; set; }
    public bool? UserInputGPS { get; set; }
    public DateTime LastUpdated { get; set; }
    public string? UpdatedBy { get; set; }
    public bool Active { get; set; }
    public bool AlwaysPromptLocations { get; set; }
    public bool? SetGps { get; set; }
    public Guid ReplID { get; set; }
}
