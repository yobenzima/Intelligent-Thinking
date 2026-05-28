using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models.ViewModels;

public class RiskViewModel
{
    [Key]
    public int RiskID { get; set; }
    public string? Risk { get; set; }
    public string? Description { get; set; }
    public int RiskPriorityTypeID { get; set; }
    public int OrderBy { get; set; }
    public string? UpdatedBy { get; set; }
    public DateTime LastUpdated { get; set; }
    public bool Active { get; set; }
}
