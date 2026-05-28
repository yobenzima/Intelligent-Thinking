using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class AuditResultComment
{
    [Key]
    public int AuditResultCommentID { get; set; }
    [Required]
    public int SiteAuditID { get; set; }
    [Required]
    public int QuestionID { get; set; }
    public int? OptionID { get; set; }
    public int? MultiResultIndex { get; set; }
    public int? CommentID { get; set; }
    [MaxLength(400)]
    public string? Comment { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string? UpdatedBy { get; set; }
    [Required]
    public Guid ReplID { get; set; }
}
 