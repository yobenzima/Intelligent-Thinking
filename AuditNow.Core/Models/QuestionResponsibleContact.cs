using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class QuestionResponsibleContact : BaseEntity
{
    [Required]
    public long ClauseID { get; set; }
    [Required]
    public long QuestionID { get; set; }
    [Required]
    public long ContactID { get; set; }
    [Required]
    public int JobTitleID { get; set; }
    [Required]
    public bool IsMainContact { get; set; }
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
 