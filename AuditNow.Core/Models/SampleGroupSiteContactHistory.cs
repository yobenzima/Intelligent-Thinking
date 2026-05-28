using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class SampleGroupSiteContactHistory
{
    [Key]
    public int SampleGroupSiteContactHistoryID { get; set; }
    [Required]
    public int SampleGroupSiteID { get; set; }
    public int? PreviousLaboratoryUserID { get; set; }
    public int? PreviousLaboratoryContactID { get; set; }
    public int? CurrentLaboratoryUserID { get; set; }
    public int? CurrentLaboratoryContactID { get; set; }
    [MaxLength(400)]
    public string? Comment { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
}
 