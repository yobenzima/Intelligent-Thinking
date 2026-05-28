using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class IncidentEmail : BaseEntity
{
    [Required]
    public long IncidentID { get; set; }
    public DateTime? IncidentDate { get; set; }
    public string? TimeToEsculate { get; set; }
    public int? NumberOfMailsSent { get; set; }
    public string? IncidentActionIDList { get; set; }
    public int? NumberOfIncidentActions { get; set; }
    [Required]
    public bool FirstEmailSentCheck { get; set; }
    public string? FirstEmailSentTo { get; set; }
    [Required]
    public bool Esculated { get; set; }
    public DateTime? EsculatedDate { get; set; }
    [Required]
    public bool EsculatedEmailSentCheck { get; set; }
    public string? EsculatedEmailSentTo { get; set; }
    [Required]
    public bool Completed { get; set; }
}
 