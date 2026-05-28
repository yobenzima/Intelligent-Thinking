using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using AuditNow.CrossCutting.Identity.Identity.User;
using AuditNow.CrossCutting.Identity.Models.ViewModels;
using AuditNow.Web.Services;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace AuditNow.Web.Controllers;

[Route("auth")]
public sealed class AuthController : Controller
{
    private readonly AuthApiClient mAuthApiClient;
    private readonly AppJwtSettings mAppJwtSettings;
    private readonly ILogger<AuthController> mLogger;

    public AuthController(
        AuthApiClient authApiClient,
        IOptions<AppJwtSettings> appJwtSettings,
        ILogger<AuthController> logger)
    {
        mAuthApiClient = authApiClient;
        mAppJwtSettings = appJwtSettings.Value;
        mLogger = logger;
    }

    [HttpPost("login")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login([FromForm] LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return Redirect(BuildAuthRedirect("signin", "Please provide a valid email address and password.", model.ReturnUrl, model.Email));
        }

        try
        {
            var authResponse = await mAuthApiClient.LoginAsync(model).ConfigureAwait(false);
            await SignInUserAsync(authResponse.AccessToken!, model.RememberMe).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            mLogger.LogWarning(ex, "Login failed for {Email}", model.Email);
            return Redirect(BuildAuthRedirect("signin", ex.Message, model.ReturnUrl, model.Email));
        }

        if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
        {
            return LocalRedirect(model.ReturnUrl);
        }

        return LocalRedirect("/");
    }

    [HttpPost("logout")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout([FromForm] string? returnUrl)
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme).ConfigureAwait(false);

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return LocalRedirect("/");
    }

    private async Task SignInUserAsync(string token, bool rememberMe)
    {
        var principal = ValidateJwtToken(token) ?? throw new SecurityTokenException("Invalid token");
        var jwtToken = new JwtSecurityTokenHandler().ReadJwtToken(token);
        var claims = principal.Claims.ToList();

        if (!claims.Any(c => c.Type == "access-token"))
        {
            claims.Add(new Claim("access-token", token));
        }

        if (!claims.Any(c => c.Type == ClaimTypes.Name))
        {
            var nameClaim = claims.FirstOrDefault(c => c.Type == "unique_name" || c.Type == "sub" || c.Type == ClaimTypes.Email);
            if (nameClaim is not null)
            {
                claims.Add(new Claim(ClaimTypes.Name, nameClaim.Value));
            }
        }

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var authProperties = new AuthenticationProperties
        {
            IsPersistent = rememberMe,
            ExpiresUtc = jwtToken.ValidTo
        };

        authProperties.StoreTokens(
        [
            new AuthenticationToken
            {
                Name = "access_token",
                Value = token
            }
        ]);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            authProperties).ConfigureAwait(false);
    }

    private ClaimsPrincipal? ValidateJwtToken(string token)
    {
        if (string.IsNullOrWhiteSpace(mAppJwtSettings.SecretKey))
        {
            throw new InvalidOperationException("AppJwtSettings.SecretKey is not configured for the web application.");
        }

        var tokenHandler = new JwtSecurityTokenHandler();
        var validationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = mAppJwtSettings.Issuer,
            ValidateAudience = true,
            ValidAudience = mAppJwtSettings.Audience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(mAppJwtSettings.SecretKey))
        };

        try
        {
            return tokenHandler.ValidateToken(token, validationParameters, out _);
        }
        catch (Exception ex)
        {
            mLogger.LogWarning(ex, "Token validation failed during sign-in.");
            return null;
        }
    }

    private static string BuildAuthRedirect(string authMode, string error, string? returnUrl, string? email = null)
    {
        var basePath = !string.IsNullOrWhiteSpace(returnUrl) && returnUrl.StartsWith('/')
            ? returnUrl
            : "/";

        var query = new List<string>
        {
            $"auth={Uri.EscapeDataString(authMode)}",
            $"error={Uri.EscapeDataString(error)}"
        };

        if (!string.IsNullOrWhiteSpace(returnUrl))
        {
            query.Add($"returnUrl={Uri.EscapeDataString(returnUrl)}");
        }

        if (!string.IsNullOrWhiteSpace(email))
        {
            query.Add($"email={Uri.EscapeDataString(email)}");
        }

        return $"{basePath}?{string.Join("&", query)}";
    }
}