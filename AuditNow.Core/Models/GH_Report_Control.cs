using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class GH_Report_Control : BaseEntity
{
    [Required]
    public int SiteAuditID { get; set; }
    public bool? IsProcessed { get; set; }
    public DateTime? DateProcessed { get; set; }
}
 