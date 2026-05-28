using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class QuestionActions
{
    [Key]
    public int QuestionActionID { get; set; }
    [Required]
    public int QuestionID { get; set; }
    [Required]
    [MaxLength(6000)]
    public string Action { get; set; } 
    public bool? IsTaken { get; set; }
    public bool? IsRequired { get; set; }
    [Required]
    [MaxLength(100)]
    public string UpdatedBy { get; set; } 
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    public bool Active { get; set; }
    [Required]
    public Guid ReplID { get; set; }
}
 