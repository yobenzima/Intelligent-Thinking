// Services/EmailService.cs
using AuditNow.Core.Events;
using AuditNow.CrossCutting.Identity.Identity.User;
using AuditNow.CrossCutting.Identity.Infrastructure.Email;

using MailKit.Security;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

using MimeKit;

namespace AuditNow.Services.Emails;
/// <summary>
/// Email service implementation
/// </summary>
public class EmailService : IEmailService
{
    private readonly IConfiguration mConfiguration;
    private readonly IEventPublisher mEventPublisher;
    private readonly EmailSettings mEmailSettings;

    public EmailService(IConfiguration configuration, IEventPublisher eventPublisher, IOptions<EmailSettings> emailSettingsOptions)
    {
        mConfiguration = configuration;
        mEventPublisher = eventPublisher;
        mEmailSettings = emailSettingsOptions.Value;
    }

    public async Task SendConfirmationEmailAsync(string toEmail, string confirmationCode)
    {
        var tEmailSettings = mEmailSettings;
        if(tEmailSettings is null)
            throw new InvalidOperationException("Email settings service not configured.");

        var tFromEmail = tEmailSettings.Username;

        var tMessage = new MimeMessage();
        tMessage.From.Add(new MailboxAddress("Audit Now", tFromEmail));
        tMessage.To.Add(new MailboxAddress("", toEmail));
        tMessage.Subject = "Confirm Your Account";

        var body = new BodyBuilder
        {
            HtmlBody = $"<h1>Confirm your registration</h1><p>Please use the following code to confirm your registration: <strong>{confirmationCode}</strong></p>"
        };
        tMessage.Body = body.ToMessageBody();

        await SendEmailAsync(tMessage);
    }

    public async Task SendPasswordResetEmailAsync(string toEmail, string resetLink)
    {
        var tEmailSettings = mEmailSettings;
        if(tEmailSettings is null)
            throw new InvalidOperationException("Email settings service not configured.");

        var tFromEmail = tEmailSettings.Username;

        var tMessage = new MimeMessage();
        tMessage.From.Add(new MailboxAddress("Audit Now", tFromEmail));
        tMessage.To.Add(new MailboxAddress("", toEmail));
        tMessage.Subject = "Reset Your Password";

        var tEmailBody = new BodyBuilder
        {
            HtmlBody = $"<h1>Password Reset</h1><p>To reset your password, click this link: <a href='{resetLink}'>Reset Password</a></p>"
        };
        tMessage.Body = tEmailBody.ToMessageBody();

        await SendEmailAsync(tMessage);
    }

    private async Task SendEmailAsync(MimeMessage message)
    {
        var tEmailSettings = mEmailSettings;
        if(tEmailSettings is null)
            throw new InvalidOperationException("Email Settings Not Configured.");

        var tSmtpServer = tEmailSettings.SmtpServer;
        var tPort = tEmailSettings.SmtpPort!;
        var tUsername = tEmailSettings.Username;
        var tPassword = tEmailSettings.Password;

        using(var tSmtpClient = new MailKit.Net.Smtp.SmtpClient())
        {
            await tSmtpClient.ConnectAsync(tSmtpServer, tPort, false);
            await tSmtpClient.AuthenticateAsync(tUsername, tPassword);
            await tSmtpClient.SendAsync(message);
            await tSmtpClient.DisconnectAsync(true);
        }
    }
}
