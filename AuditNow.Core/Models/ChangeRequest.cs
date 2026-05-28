using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class ChangeRequest
{
    [Key]
    public long ChangeRequestID { get; set; }
    [Required]
    public int ScheduledUserID { get; set; }
    [Required]
    public int AccountID { get; set; }
    [Required]
    [MaxLength(500)]
    public string? Name { get; set; } 
    [Required]
    [MaxLength(500)]
    public string? Surname { get; set; } 
    [Required]
    [MaxLength(500)]
    public string? Email { get; set; } 
    [Required]
    public DateTime DateCreate { get; set; }
    [Required]
    public DateTime DateDue { get; set; }
    public DateTime? DateClosed { get; set; }
    [Required]
    [MaxLength(500)]
    public string? Status { get; set; } 
    [Required]
    public string? Description { get; set; } 
    [Required]
    [MaxLength(500)]
    public string? Priority { get; set; } 
    public int? SupervisorUserID { get; set; }
    [MaxLength(500)]
    public string? SupervisorName { get; set; }
    [MaxLength(500)]
    public string? SupervisorSurname { get; set; }
    [MaxLength(500)]
    public string? SupervisorEmail { get; set; }
    public DateTime? SupervisorActionDate { get; set; }
    public string? SupervisorComment { get; set; }
    public int? IThinkSupportAgentUserID { get; set; }
    public string? IThinkSupportAgentUserComment { get; set; }
    public string? URL { get; set; }
}
 