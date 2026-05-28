using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class SiteAuditWorkflowStepState
{
    [Key]
    public long WorkflowStepStateID { get; set; }

    public int SiteAuditID { get; set; }

    public int WorkflowDefinitionID { get; set; }

    [Required]
    [StringLength(50)]
    public string StepKey { get; set; } = string.Empty;

    public bool IsDirty { get; set; }

    public bool IsPersisted { get; set; }

    public DateTime? LastPersistedUtc { get; set; }

    public DateTime LastUpdatedUtc { get; set; } = DateTime.UtcNow;

    [StringLength(100)]
    public string? UpdatedBy { get; set; }
}
