using AuditNow.CrossCutting.Identity.Identity.User;
using AuditNow.CrossCutting.Identity.Models;

namespace AuditNow.Services.JwtTokens
{
    public interface ITokenService
    {
        string GenerateJwtToken(ApplicationUser user);
        (string AccessToken, RefreshToken RefreshToken) GenerateJwtTokens(ApplicationUser user);
        RefreshToken GenerateRefreshToken(Guid userId, string jwtId);
        Task<Guid> InsertTokenAsync(RefreshToken token);
    }
}