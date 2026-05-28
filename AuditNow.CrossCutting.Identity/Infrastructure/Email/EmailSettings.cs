namespace AuditNow.CrossCutting.Identity.Infrastructure.Email;

public class EmailSettings
{
    public string? SmtpServer { get; set; }
    public int SmtpPort { get; set; }
    public string? Username { get; set; }
    public string? Password { get; set; }
}