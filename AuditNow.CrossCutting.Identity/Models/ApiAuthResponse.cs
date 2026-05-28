namespace AuditNow.CrossCutting.Identity.Models;

public class ApiAuthResponse
{
    public string? AccessToken { get; set; }
    public string? RefreshToken { get; set; }
}
