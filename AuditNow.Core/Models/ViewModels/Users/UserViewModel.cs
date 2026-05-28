using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core.Models.ViewModels.Users;

public class UserViewModel
{
    [Key]
    public int UserID { get; set; }
    public string? UserName { get; set; } 
    public string? Password { get; set; } 
    public string? Hint { get; set; }
    public string? Salutation { get; set; } 
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? JobTitle { get; set; }
    public int? ResponsiblePersonID { get; set; }
    public string? Email { get; set; }
    public string? Address1 { get; set; }
    public string? Address2 { get; set; }
    public string? Address3 { get; set; }
    public string? Address4 { get; set; }
    public string? PostCode { get; set; }
    public string? Telephone { get; set; }
    public string? Fax { get; set; }
    public string? Mobile { get; set; }
    public bool IsAdmin { get; set; }
    public bool RunEmailEngine { get; set; }
    public bool IsAuditor { get; set; }
    public bool IsAuthor { get; set; }
    public bool IsApprover { get; set; }
    public bool IsUser { get; set; }
    public bool? IsLoggedOn { get; set; }
    public bool? IsManager { get; set; }
    public bool IsCreateIncident { get; set; }
    public bool IsTakeActions { get; set; }
    public int? UserProfileID { get; set; }
    public int? HandheldProfileID { get; set; }
    public int? ManagerNameID { get; set; }
    public bool? IsEqual { get; set; }
    public bool SendEmail { get; set; }
    public bool SendSMS { get; set; }
    public string? MachineID { get; set; }
    public DateTime? LastSyncronisation { get; set; }
    public decimal? CostValue { get; set; }
    public int AuditDaysBack { get; set; }
    public int AuditDaysForward { get; set; }
    public DateTime? LastUpdated { get; set; }
    public string? UpdatedBy { get; set; }
    public int? ReportPermissionID { get; set; }
    public bool? IsPasswordChanged { get; set; }
    public bool? Active { get; set; }
    public Guid ReplID { get; set; }
}

