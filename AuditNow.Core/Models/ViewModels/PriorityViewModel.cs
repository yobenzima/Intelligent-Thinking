using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core.Models.ViewModels;

public class PriorityViewModel
{
    [Key]
    public int PriorityID { get; set; }
    public string? Priority { get; set; }
    public string? Description { get; set; }
    public long TimeToEscalate { get; set; }
    public int RiskPriorityTypeID { get; set; }
    public int OrderBy { get; set; }
    public string? UpdatedBy { get; set; }
    public DateTime LastUpdated { get; set; }
    public bool Active { get; set; }
}
