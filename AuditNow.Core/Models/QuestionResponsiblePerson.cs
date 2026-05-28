using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class QuestionResponsiblePerson : BaseEntity
{
    [Required]
    public int ClauseID { get; set; }
    [Required]
    public int QuestionID { get; set; }
    [Required]
    public int ResponsiblePersonID { get; set; }
    [Required]
    public int JobTitleID { get; set; }
    [Required]
    [MaxLength(50)]
    public string UpdatedBy { get; set; } 
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    public bool Active { get; set; }
    [Required]
    public Guid ReplID { get; set; }
}
 