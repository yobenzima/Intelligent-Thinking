using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.CrossCutting.Identity.Identity.User;

public class GoogleReCaptchaSettings
{
    public string? SiteKey { get; set; }
    public string? SecretKey { get; set; }
}
