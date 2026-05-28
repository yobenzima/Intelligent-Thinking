using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.CrossCutting.Identity.Models.ViewModels;
public class ConfirmRegistrationViewModel
{
    public string? Email { get; set; }
    public string? Code { get; set; }
    public string? SiteDomain { get; set; }
}
