namespace AuditNow.CrossCutting.Identity.Identity.User;

public class AppJwtSettings
{
    public string? SecretKey { get; set; }
    public int ExpirationTimeInMinutes { get; set; }
    public int RefreshTokenExpirationInMinutes { get; set; }
    public string Issuer { get; set; } = "AuditNow.Identity";
    public string Audience { get; set; } = "Api";
}