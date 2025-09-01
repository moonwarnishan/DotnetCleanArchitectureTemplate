using CleanAuth.Domain.Entities;
using System.Security.Claims;

namespace CleanAuth.Application.Interfaces;

public interface ITokenService
{
    Task<string> GenerateAccessTokenAsync(ApplicationUser user);
    Task<RefreshToken> GenerateRefreshTokenAsync(string userId, string ipAddress, string userAgent);
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
    Task<bool> ValidateRefreshTokenAsync(string refreshToken);
    Task RevokeRefreshTokenAsync(string refreshToken, string revokedBy);
}