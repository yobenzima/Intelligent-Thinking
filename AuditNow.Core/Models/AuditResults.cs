using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class AuditResults
{
    [Key]
    public int ResultID { get; set; }
    [Required]
    public int SiteAuditID { get; set; }
    [Required]
    public int QuestionID { get; set; }
    public int? OptionID { get; set; }
    public int? SectionID { get; set; }
    public int? SubSectionID { get; set; }
    public int? LocationID { get; set; }
    [MaxLength(500)]
    public string? QuestionValue { get; set; }
    public decimal? ResultValue { get; set; }
    [MaxLength(500)]
    public string? FixedValue { get; set; }
    [MaxLength(500)]
    public string? VariableValue { get; set; }
    public bool? IsOptional { get; set; }
    [Required]
    public bool IsNonSignedOff { get; set; }
    public bool? IsLinkedResult { get; set; }
    public int? NonConformanceTypeID { get; set; }
    public int? ResponsiblePersonID { get; set; }
    [MaxLength(8000)]
    public string? ActionsTaken { get; set; }
    [MaxLength(8000)]
    public string? ActionsRequired { get; set; }
    [MaxLength(8000)]
    public string? Comments { get; set; }
    public int? DefaultActionID { get; set; }
    public int? DefaultCommentID { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string? UpdatedBy { get; set; }
    [Required]
    public Guid ReplID { get; set; }
    [MaxLength(500)]
    public string? GPSCoordinates { get; set; }
    [MaxLength(500)]
    public string? UserInputGPS { get; set; }
}
 