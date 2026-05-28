using AuditNow.Core.Data;
using AuditNow.Core.Models;
using AuditNow.CrossCutting.Identity.Data;
using AuditNow.CrossCutting.Identity.Identity.User;
using AuditNow.CrossCutting.Identity.Models;
using AuditNow.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

using System;
using System.Collections.Generic;
//using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Services.JwtTokens;

public class TokenService : ITokenService
{
    private readonly AuditNowIdentityDbContext mAuditNowIdentityDbContext;
    //private readonly AuditNowDbContext mAuditNowDbContext;
    private readonly IServiceProvider mServiceProvider;
    private readonly AppJwtSettings mJwtSettings;
    public TokenService(AuditNowIdentityDbContext auditNowIdentityDbContext,
                        //AuditNowDbContext auditNowDbContext,
                        IServiceProvider serviceProvider,
                        IOptions<AppJwtSettings> jwtSettings)
    {
        mAuditNowIdentityDbContext = auditNowIdentityDbContext;
        //mAuditNowDbContext = auditNowDbContext;
        mServiceProvider = serviceProvider;
        mJwtSettings = jwtSettings.Value;
    }

    public async Task<Guid> InsertTokenAsync(RefreshToken token)
    {
        var tRefreshTokenRepository = mServiceProvider.GetService<IRepository<RefreshToken>>();

        if (tRefreshTokenRepository is null)
            throw new InvalidOperationException("IRepository<RefreshToken> service is not registered.");

        token.Id = Guid.NewGuid();
        using var tTransaction = mAuditNowIdentityDbContext.Database.BeginTransaction();
        await tRefreshTokenRepository.InsertAsync(token);
        tTransaction.Commit();
        return await Task.FromResult(token.Id);
    }

    public string GenerateJwtToken(ApplicationUser user)
    {
        // Get user roles
        var tUserRoles = mAuditNowIdentityDbContext.UserRoles
            .Where(ur => ur.UserId == user.Id)
            .Join(mAuditNowIdentityDbContext.Roles,
                  ur => ur.RoleId,
                  r => r.Id,
                  (ur, r) => r.Name)
            .ToList();

        var tFirstName = user.FirstName?.Trim() ?? string.Empty;
        var tLastName = user.LastName?.Trim() ?? string.Empty;
        var tFullName = string.Join(" ", new[] { tFirstName, tLastName }.Where(x => !string.IsNullOrWhiteSpace(x)));
        var tDisplayName = string.IsNullOrWhiteSpace(tFullName) ? (user.Email ?? string.Empty) : tFullName;

        List<Claim> tClaims =
        [
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            //new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.Name, tDisplayName),
            new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
            new Claim(ClaimTypes.GivenName, tFirstName),
            new Claim(ClaimTypes.Surname, tLastName),
            new Claim("avatar_url", user.AvatarUrl ?? string.Empty),
            //new Claim(ClaimTypes.Role, "User"),
            ..tUserRoles
                .Where(role => !string.IsNullOrEmpty(role))
                .Select(role => new Claim(ClaimTypes.Role, role!))
        ];

        var tKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(mJwtSettings!.SecretKey!));
        var tCredentials = new SigningCredentials(tKey, SecurityAlgorithms.HmacSha256);
        var tExpires = DateTime.Now.AddMinutes(mJwtSettings.ExpirationTimeInMinutes);

        var tTokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(tClaims),
            Expires = tExpires,
            SigningCredentials = tCredentials,
            Issuer = mJwtSettings.Issuer,
            Audience = mJwtSettings.Audience
        };

        var tTokenHandler = new JsonWebTokenHandler();
        string tTokenString = tTokenHandler.CreateToken(tTokenDescriptor);
        return tTokenString;
    }

    public RefreshToken GenerateRefreshToken(Guid userId, string ipAddress)
    {
        var tExpires = DateTime.Now.AddMinutes(mJwtSettings.RefreshTokenExpirationInMinutes);

        var tRefreshToken = new RefreshToken
        {
            IpAddress = ipAddress,
            UserId = userId,
            CreationDate = DateTime.Now,
            ExpiryDate = tExpires, // Refresh tokens can be long-lived
            IsUsed = false,
            IsRevoked = false,
            Token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64))
        };

        return tRefreshToken;
    }

    public (string AccessToken, RefreshToken RefreshToken) GenerateJwtTokens(ApplicationUser user)
    {
        var tAccessToken = GenerateJwtToken(user);
        var tIpAddress = GetIpAddress();
        var tRefreshToken = GenerateRefreshToken(user.Id, tIpAddress);

        return (tAccessToken, tRefreshToken);
    }

    private string GetIpAddress()
    {
        // Get the IP address from the current HTTP context
        var tHttpContext = mServiceProvider.GetService<IHttpContextAccessor>()?.HttpContext;
        if (tHttpContext is not null)
        {
            if (tHttpContext.Request != null && tHttpContext.Request.Headers != null)
            {
                if (tHttpContext.Request.Headers.TryGetValue("X-Forwarded-For", out var forwardedFor) && !StringValues.IsNullOrEmpty(forwardedFor))
                {
                    return forwardedFor.ToString();
                }
                return tHttpContext.Connection?.RemoteIpAddress?.ToString() ?? "unknown";
            }
        }
        return "unknown";
    }
}
