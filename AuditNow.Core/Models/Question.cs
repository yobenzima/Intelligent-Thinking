using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditNow.Core.Models;

public class Question
{
    [Key]
    public int QuestionID { get; set; }
    public int? ParentQuestionID { get; set; }
    public int? LinkedQuestionID { get; set; }
    public int? ParentQuestionOptionID { get; set; }
    public int? ClauseID { get; set; }
    public int? SubClauseID { get; set; }
    public int? SectionID { get; set; }
    public int? SubSectionID { get; set; }
    [Required]
    [MaxLength(8000)]
    [Column("Question")]
    public string? QuestionName { get; set; }
    [MaxLength(30)]
    public string? QuestionNumber { get; set; }
    [MaxLength(8000)]
    public string? QuestionStandard { get; set; }
    [Required]
    public int OriginalQuestionID { get; set; }
    [Required]
    public int QuestionOrder { get; set; }
    [Required]
    public int QuestionTotalScore { get; set; }
    [Required]
    public int QuestionTypeID { get; set; }
    [Required]
    public int QuestionCategoryID { get; set; }
    public int? UnitTypeID { get; set; }
    [Required]
    public bool ShowSelectedReccommendations { get; set; }
    public bool? IsMultiResult { get; set; }
    public bool? IsMultiComment { get; set; }
    [Required]
    public bool AlowComments { get; set; }
    [Required]
    public bool IsOptional { get; set; }
    [Required]
    public bool OptionalCommentsMandatory { get; set; }
    [Required]
    public bool TakePhotoGraph { get; set; }
    [Required]
    public bool RecordNotes { get; set; }
    [Required]
    public bool AllowActions { get; set; }
    public bool? IsAutomated { get; set; }
    public bool? IsConsequential { get; set; }
    [MaxLength(8000)]
    public string? AuditNotes { get; set; }
    [Required]
    public bool Approved { get; set; }
    public int? ApprovedID { get; set; }
    public DateTime? DateApproved { get; set; }
    public int? RiskPriorityTypeID { get; set; }
    public int? RiskID { get; set; }
    public int? Priority { get; set; }
    public int? ImpactLevel { get; set; }
    public bool? UserInputGPS { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string? UpdatedBy { get; set; }
    [Required]
    public bool Active { get; set; }
    [Required]
    public Guid ReplID { get; set; }
    [Required]
    public bool AlwaysPromptLocations { get; set; }
    public bool? SetGps { get; set; }
}
 