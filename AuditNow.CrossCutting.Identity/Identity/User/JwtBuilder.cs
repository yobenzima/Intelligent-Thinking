using AuditNow.Core.GuardClauses;
using AuditNow.CrossCutting.Identity.Models;

using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;

namespace AuditNow.CrossCutting.Identity.Identity.User;

public class JwtBuilder<TIdentityUser, TKey> where TIdentityUser : IdentityUser<TKey> where TKey : IEquatable<TKey>
{
    private UserManager<TIdentityUser>? mUserManager;
    private AppJwtSettings? mAppJwtSettings;
    private TIdentityUser? mUser;
    private ICollection<Claim>? mUserClaims;
    private ICollection<Claim>? mJwtClaims;
    private ClaimsIdentity? mIdentityClaims;

    public JwtBuilder<TIdentityUser, TKey> WithUserManager(UserManager<TIdentityUser> userManager)
    {
        mUserManager = userManager ?? throw new ArgumentException(nameof(userManager));
        return this;
    }

    public JwtBuilder<TIdentityUser, TKey> WithJwtSettings(AppJwtSettings appJwtSettings)
    {
        mAppJwtSettings = appJwtSettings ?? throw new ArgumentException(nameof(appJwtSettings));
        return this;
    }

    public JwtBuilder<TIdentityUser, TKey> WithEmail(string email)
    {
        //if(string.IsNullOrEmpty(email)) throw new ArgumentException(nameof(email));
        Guard.Against.NullOrEmpty(nameof(email), "Email Address Cannot Be Null");

        mUser = mUserManager?.FindByEmailAsync(email).Result;
        mUserClaims = new List<Claim>();
        mJwtClaims = new List<Claim>();
        mIdentityClaims = new ClaimsIdentity();

        return this;
    }

    public JwtBuilder<TIdentityUser, TKey> WithJwtClaims()
    {
        mJwtClaims?.Add(new Claim(JwtRegisteredClaimNames.Sub, mUser.Id.ToString()));
        mJwtClaims?.Add(new Claim(JwtRegisteredClaimNames.Email, mUser.Email));
        mJwtClaims?.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));
        mJwtClaims?.Add(new Claim(JwtRegisteredClaimNames.Nbf, ToUnixEpochDate(DateTime.Now).ToString()));
        mJwtClaims?.Add(new Claim(JwtRegisteredClaimNames.Iat, ToUnixEpochDate(DateTime.Now).ToString(), ClaimValueTypes.Integer64));

        mIdentityClaims?.AddClaims(mJwtClaims);

        return this;
    }

    public JwtBuilder<TIdentityUser, TKey> WithUserClaims()
    {
        mUserClaims = mUserManager?.GetClaimsAsync(mUser).Result;
        mIdentityClaims?.AddClaims(mUserClaims);

        return this;
    }

    public JwtBuilder<TIdentityUser, TKey> WithUserRoles()
    {
        var userRoles = mUserManager?.GetRolesAsync(mUser).Result;
        userRoles?.ToList().ForEach(r => mIdentityClaims?.AddClaim(new Claim("role", r)));

        return this;
    }

    public string BuildToken()
    {
        var tTokenHandler = new JwtSecurityTokenHandler();
        var tKey = Encoding.ASCII.GetBytes(mAppJwtSettings.SecretKey);
        var tToken = tTokenHandler.CreateToken(new SecurityTokenDescriptor
        {
            Issuer = mAppJwtSettings.Issuer,
            Audience = mAppJwtSettings.Audience,
            Subject = mIdentityClaims,
            Expires = DateTime.Now.AddHours(mAppJwtSettings.ExpirationTimeInMinutes),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(tKey),
                SecurityAlgorithms.HmacSha256Signature)
        });

        return tTokenHandler.WriteToken(tToken);
    }

    public UserResponse BuildUserResponse()
    {
        var user = new UserResponse
        {
            AccessToken = BuildToken(),
            ExpiresIn = TimeSpan.FromHours(mAppJwtSettings.ExpirationTimeInMinutes).TotalSeconds,
            UserToken = new UserToken
            {
                Id = mUser.Id,
                Email = mUser.Email,
                Claims = mUserClaims.Select(c => new UserClaim { Type = c.Type, Value = c.Value })
            }
        };

        return user;
    }

    private static long ToUnixEpochDate(DateTime date)
        => (long)Math.Round((date.ToUniversalTime() - new DateTimeOffset(1970, 1, 1, 0, 0, 0, TimeSpan.Zero))
            .TotalSeconds);
}

public class JwtBuilder<TIdentityUser> : JwtBuilder<TIdentityUser, string> where TIdentityUser : IdentityUser<string> { }

public sealed class JwtBuilder : JwtBuilder<IdentityUser> { }
