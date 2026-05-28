using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core.Models.ViewModels;

public class AccountsViewModel
{
    [Key]
    public int AccountID { get; set; }
    public int? AccountGroupID { get; set; }
    public string? AccountName { get; set; } 
    public int? ParentAccountID { get; set; }
    public string? Logo { get; set; }
    public string? LogoPath { get; set; }
    public string? Telephone { get; set; }
    public string? Fax { get; set; }
    public string? Email { get; set; }
    public string? Website { get; set; }
    public string Address1 { get; set; } 
    public string Address2 { get; set; } 
    public string? Address3 { get; set; }
    public string? Address4 { get; set; }
    public string? PostCode { get; set; }
    public int? LastRefAutoNumber { get; set; }
    public int? DateRange { get; set; }
    public DateTime LastUpdated { get; set; }
    public string UpdatedBy { get; set; } 
    public bool Active { get; set; }
}
