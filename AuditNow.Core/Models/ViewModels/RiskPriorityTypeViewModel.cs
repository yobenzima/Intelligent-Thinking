using System;
using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models.ViewModels;

public class RiskPriorityTypeViewModel
{
    [Key]
    public int RiskPriorityTypeID { get; set; }
    public string? RiskPriority { get; set; }
    public string? Description { get; set; }
    public string? UpdatedBy { get; set; }
    public DateTime LastUpdated { get; set; }
    public bool Active { get; set; }
}
