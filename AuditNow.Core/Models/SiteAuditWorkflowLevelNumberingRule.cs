using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class SiteAuditWorkflowLevelNumberingRule
{
    [Key]
    public int WorkflowLevelNumberingRuleID { get; set; }

    public int WorkflowDefinitionID { get; set; }

    [Required]
    [StringLength(50)]
    public string NodeType { get; set; } = string.Empty;

    [StringLength(120)]
    public string? NumberPattern { get; set; }

    [StringLength(8)]
    public string Separator { get; set; } = ".";

    public int? PadWidth { get; set; }

    public bool ResetOnParentChange { get; set; } = true;

    public bool AllowOverride { get; set; } = true;

    public bool IsEnabled { get; set; } = true;
}
