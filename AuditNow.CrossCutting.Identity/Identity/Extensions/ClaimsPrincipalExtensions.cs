using System.Security.Claims;
using System;
using System.IdentityModel.Tokens.Jwt;

namespace AuditNow.Core.Domain.Identity.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static string? GetUserId(this ClaimsPrincipal principal)
    {
        if (principal == null)
            throw new ArgumentException(nameof(principal));

        var tClaim = principal.FindFirst(JwtRegisteredClaimNames.Sub);
        if (tClaim is null)
            tClaim = principal.FindFirst(ClaimTypes.NameIdentifier);

        return tClaim?.Value;
    }

    public static string? GetUserEmail(this ClaimsPrincipal principal)
    {
        if (principal == null)
            throw new ArgumentException(nameof(principal));

        var tClaim = principal.FindFirst(JwtRegisteredClaimNames.Sub);
        if (tClaim is null)
            tClaim = principal.FindFirst(ClaimTypes.Email);

        return tClaim?.Value;
    }
    public static string? GetUserId(this ClaimsIdentity principal)
    {
        if (principal == null)
            throw new ArgumentException(nameof(principal));

        var tClaim = principal.FindFirst(JwtRegisteredClaimNames.Sub);
        if (tClaim is null)
            tClaim = principal.FindFirst(ClaimTypes.NameIdentifier);

        return tClaim?.Value;
    }

    public static string? GetUserEmail(this ClaimsIdentity principal)
    {
        if (principal == null)
            throw new ArgumentException(nameof(principal));

        var tClaim = principal.FindFirst(JwtRegisteredClaimNames.Sub);
        if (tClaim is null)
            tClaim = principal.FindFirst(ClaimTypes.Email);

        return tClaim?.Value;
    }
}