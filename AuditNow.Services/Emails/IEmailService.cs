using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Services.Emails;
/// <summary>
/// Email service interface
/// </summary>
public interface IEmailService
{
    Task SendConfirmationEmailAsync(string toEmail, string confirmationCode);
    Task SendPasswordResetEmailAsync(string toEmail, string resetLink);
}
