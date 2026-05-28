using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class SiteAuditWorkflowDefinition
{
    [Key]
    public int WorkflowDefinitionID { get; set; }

    [Required]
    [StringLength(64)]
    public string SystemName { get; set; } = string.Empty;

    [Required]
    [StringLength(128)]
    public string DisplayName { get; set; } = string.Empty;

    public int VersionNo { get; set; } = 1;

    public bool IsActive { get; set; } = true;

    public DateTime LastUpdatedUtc { get; set; } = DateTime.UtcNow;

    [StringLength(100)]
    public string? UpdatedBy { get; set; }
}
