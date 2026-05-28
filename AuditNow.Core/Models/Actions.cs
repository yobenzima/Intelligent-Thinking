using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditNow.Core.Models;

public class Actions
{
    [Key]
    public int ActionsID { get; set; }
    [Required]
    [MaxLength(100)]
    [Column("Actions")]
    public string? ActionsName { get; set; }
    [MaxLength(8000)]
    public string? Description { get; set; }
    [Required]
    public bool IsActionTaken { get; set; }
    [Required]
    public bool IsGlobal { get; set; }
    [Required]
    public bool IsActionReassignment { get; set; }
    [Required]
    public bool IsActionReactivation { get; set; }
    public bool? IsActionEscalation { get; set; }
    public bool? IsActionDelayEscalation { get; set; }
    [Required]
    public bool IsFeedbackAction { get; set; }
    public bool? IsRootCause { get; set; }
    public bool? IsStatusAction { get; set; }
    [Required]
    [MaxLength(50)]
    public string? UpdatedBy { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    public bool Active { get; set; }
}
 