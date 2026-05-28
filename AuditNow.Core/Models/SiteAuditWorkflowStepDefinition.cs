using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class SiteAuditWorkflowStepDefinition
{
    [Key]
    public int WorkflowStepDefinitionID { get; set; }

    public int WorkflowDefinitionID { get; set; }

    [Required]
    [StringLength(50)]
    public string StepKey { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string StepName { get; set; } = string.Empty;

    public int StepOrder { get; set; }

    [StringLength(50)]
    public string? RequiredPhaseKey { get; set; }

    [StringLength(50)]
    public string? NodeType { get; set; }

    public bool IsFinalStep { get; set; }

    public bool IsActive { get; set; } = true;
}
