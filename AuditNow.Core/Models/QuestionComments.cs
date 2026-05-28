using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class QuestionComments
{
    [Key]
    public int QuestionCommentID { get; set; }
    [Required]
    public int QuestionID { get; set; }
    [Required]
    [MaxLength(6000)]
    public string? Comment { get; set; } 
    [Required]
    [MaxLength(100)]
    public string? UpdatedBy { get; set; } 
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    public bool Active { get; set; }
    [Required]
    public Guid ReplID { get; set; }
}
 