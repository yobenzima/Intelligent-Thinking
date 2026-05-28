using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class Option
{
    [Key]
    public int OptionID { get; set; }
    [Required]
    public int QuestionID { get; set; }
    public int? ParentOptionID { get; set; }
    [Required]
    [MaxLength(500)]
    public string OptionText { get; set; } 
    [MaxLength(500)]
    public string? OptionLabel { get; set; }
    public int? OrderWithinQuestion { get; set; }
    [MaxLength(8000)]
    public string? OptionReccomendation { get; set; }
    [MaxLength(8000)]
    public string? OptionCorrectiveAction { get; set; }
    [Required]
    public decimal OptionScore { get; set; }
    public long? StartRange { get; set; }
    public long? FinishRange { get; set; }
    [Required]
    public int ResponsiblePersonID { get; set; }
    [Required]
    public bool IsNonOfTheAbove { get; set; }
    [Required]
    public bool IsMandatoryComments { get; set; }
    [Required]
    public bool IsMandatoryActions { get; set; }
    public bool? IsMandatoryRecordNote { get; set; }
    public bool? IsMandatoryPhotograph { get; set; }
    public bool? IsMandatorySubQuestions { get; set; }
    public bool? IsOptional { get; set; }
    public int? NonConformanceTypeID { get; set; }
    [Required]
    public bool LogInManageNow { get; set; }
    [Required]
    public bool ShowOnReport { get; set; }
    [MaxLength(8000)]
    public string? ActionsTaken { get; set; }
    [MaxLength(8000)]
    public string? ActionRequires { get; set; }
    public bool? UseDefaultActions { get; set; }
    public bool? UseDefaultComments { get; set; }
    public int? MarkDown { get; set; }
    public int? UnitTypeID { get; set; }
    public bool? Approved { get; set; }
    public int? ApprovedID { get; set; }
    public DateTime? DateApproved { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
    [Required]
    public Guid ReplID { get; set; }
}
 