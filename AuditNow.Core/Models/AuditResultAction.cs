using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class AuditResultAction
{
    [Key]
    public int AuditResultActionID { get; set; }
    [Required]
    public int SiteAuditID { get; set; }
    [Required]
    public int QuestionID { get; set; }
    public int? OptionID { get; set; }
    public int? ActionID { get; set; }
    [MaxLength(400)]
    public string? Action { get; set; }
    [Required]
    public bool IsActionTaken { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string? UpdatedBy { get; set; }
    [Required]
    public Guid ReplID { get; set; }
    public decimal? GpsLat { get; set; }
    public decimal? GpsLong { get; set; }
}
 