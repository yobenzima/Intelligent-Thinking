using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class Updates : BaseEntity
{
    [Required]
    public int UpdateID { get; set; }
    [MaxLength(8000)]
    public string? Executable { get; set; }
    public DateTime? GoLiveDate { get; set; }
    [Required]
    public DateTime ExecutableTimeStamp { get; set; }
    [Required]
    public bool IsHandheldUpdate { get; set; }
    [Required]
    public bool IsHandheldApp { get; set; }
    [Required]
    public bool IsPCClientUpdate { get; set; }
    [Required]
    public bool IsPCClientApprove { get; set; }
    [Required]
    public bool IsPCClientApp { get; set; }
    public bool? IsPCClientReportGenerate { get; set; }
    [Required]
    public bool IsManageApp { get; set; }
    [Required]
    public bool IsManageUpdate { get; set; }
    [Required]
    public Guid ReplID { get; set; }
}
 