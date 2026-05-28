using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core.Models.ViewModels;

public class AccountGroupViewModel
{
    [Key]
    public int AccountGroupID { get; set; }
    public string? AccountGroup { get; set; }
    public string? Comments { get; set; }
    public DateTime LastUpdated { get; set; }
    public string? UpdatedBy { get; set; }
    public bool Active { get; set; }
}
