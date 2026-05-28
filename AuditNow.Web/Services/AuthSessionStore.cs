namespace AuditNow.Web.Services;

public sealed class AuthSessionStore
{
    public event Action? Changed;

    public string? AccessToken { get; private set; }

    public string? RefreshToken { get; private set; }

    public bool IsAuthenticated => !string.IsNullOrWhiteSpace(AccessToken);

    public void SetTokens(string? accessToken, string? refreshToken)
    {
        AccessToken = accessToken;
        RefreshToken = refreshToken;
        Changed?.Invoke();
    }

    public void Clear()
    {
        AccessToken = null;
        RefreshToken = null;
        Changed?.Invoke();
    }
}
