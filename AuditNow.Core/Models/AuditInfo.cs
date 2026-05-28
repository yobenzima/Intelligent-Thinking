using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditNow.Core.Models;

public class AuditInfo
{
    [Key]
    public int AuditInfoID { get; set; }
    [Required]
    public int AuditID { get; set; }
    [Required]
    [MaxLength(50)]  
    public string? AuditInfoName { get; set; }
    [Required]
    public int AuditInfoOrder { get; set; }
    [Required]
    public int QuestionTypeID { get; set; }
    [MaxLength(50)]
    public string? FilterColumn { get; set; }
    [Required]
    public bool IsFilter { get; set; }
    [Required]
    public bool IsSearchable { get; set; }
    [Required]
    public bool IsInternal { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string? UpdatedBy { get; set; }
    [Required]
    public bool Active { get; set; }
    [Required]
    public Guid ReplID { get; set; }
}
 