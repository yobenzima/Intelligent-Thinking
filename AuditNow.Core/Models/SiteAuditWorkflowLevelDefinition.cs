using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class SiteAuditWorkflowLevelDefinition
{
    [Key]
    public int WorkflowLevelDefinitionID { get; set; }

    public int WorkflowDefinitionID { get; set; }

    public int LevelOrder { get; set; }

    [Required]
    [StringLength(50)]
    public string NodeType { get; set; } = string.Empty;

    [StringLength(50)]
    public string? ParentNodeType { get; set; }

    [StringLength(50)]
    public string? PhaseKey { get; set; }

    [Required]
    [StringLength(32)]
    public string AfterCreateSelectionMode { get; set; } = "SelectCreatedNode";

    public bool AllowBatchCreate { get; set; }

    public int DefaultBatchCreateCount { get; set; } = 1;

    public bool AllowManualNumberOverride { get; set; } = true;

    public bool AutoRenumberOnInsert { get; set; }

    public bool IsLeaf { get; set; }

    public bool IsEnabled { get; set; } = true;
}
