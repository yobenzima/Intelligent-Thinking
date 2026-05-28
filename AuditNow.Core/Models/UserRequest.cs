using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class UserRequest : BaseEntity
{
    [Required]
    public long UserRequestID { get; set; }
    [Required]
    public int ScheduledUserID { get; set; }
    [Required]
    public DateTime DateRequested { get; set; }
    [Required]
    public DateTime DateDue { get; set; }
    public DateTime? DateClosed { get; set; }
    [Required]
    [MaxLength(500)]
    public string Status { get; set; } 
    [Required]
    [MaxLength(500)]
    public string Priority { get; set; } 
    [Required]
    public bool IsNewUser { get; set; }
    [Required]
    public bool IsPermanent { get; set; }
    [Required]
    [MaxLength(8000)]
    public string Name { get; set; } 
    [Required]
    [MaxLength(8000)]
    public string Surname { get; set; } 
    [MaxLength(8000)]
    public string? EmployeeNumber { get; set; }
    [MaxLength(8000)]
    public string? Title { get; set; }
    [Required]
    public int AccountID { get; set; }
    [MaxLength(8000)]
    public string? CellNumber { get; set; }
    [MaxLength(8000)]
    public string? WorkNumber { get; set; }
    [MaxLength(8000)]
    public string? FaxNumber { get; set; }
    [Required]
    [MaxLength(8000)]
    public string EmailAddress { get; set; } 
    [Required]
    [MaxLength(8000)]
    public string CurrentPosition { get; set; } 
    [MaxLength(8000)]
    public string? CostCenter { get; set; }
    [MaxLength(8000)]
    public string? LineOfBusiness { get; set; }
    [MaxLength(8000)]
    public string? Department { get; set; }
    [Required]
    [MaxLength(8000)]
    public string RequiredAccess { get; set; } 
    [MaxLength(8000)]
    public string? Duration { get; set; }
    [Required]
    [MaxLength(8000)]
    public string ReasonForAccess { get; set; } 
    [Required]
    [MaxLength(8000)]
    public string JobFunction { get; set; } 
    public int? ManagerUserID { get; set; }
    [MaxLength(8000)]
    public string? ManagerNumber { get; set; }
    public DateTime? ManagerApprovedDate { get; set; }
    [MaxLength(8000)]
    public string? ManagerComment { get; set; }
    public int? IThinkSupportAgentUserID { get; set; }
    [MaxLength(8000)]
    public string? IThinkSupportAgentUserComment { get; set; }
    public string? URL { get; set; }
}
 