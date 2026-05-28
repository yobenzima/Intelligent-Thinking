using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class SiteAuditWorkflowTransitionRule
{
    [Key]
    public int WorkflowTransitionRuleID { get; set; }

    public int WorkflowDefinitionID { get; set; }

    [Required]
    [StringLength(50)]
    public string FromStepKey { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string ToStepKey { get; set; } = string.Empty;

    [StringLength(50)]
    public string? RequiresPersistedPhaseKey { get; set; }

    public bool IsEnabled { get; set; } = true;
}
