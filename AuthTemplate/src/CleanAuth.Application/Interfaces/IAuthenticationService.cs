using CleanAuth.Application.DTOs.Auth;
using CleanAuth.Application.Common.Models;

namespace CleanAuth.Application.Interfaces;

public interface IAuthenticationService
{
    Task<Result<LoginResponseDto>> LoginAsync(LoginRequestDto request, string ipAddress, string userAgent);
    Task<Result<UserProfileDto>> RegisterAsync(RegisterRequestDto request);
    Task<Result<LoginResponseDto>> RefreshTokenAsync(RefreshTokenRequestDto request, string ipAddress, string userAgent);
    Task<Result> LogoutAsync(string userId, string refreshToken);
    Task<Result> ConfirmEmailAsync(string userId, string token);
    Task<Result> ForgotPasswordAsync(string email);
    Task<Result> ResetPasswordAsync(string email, string token, string newPassword);
}