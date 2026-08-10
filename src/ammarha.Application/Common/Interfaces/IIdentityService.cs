using ammarha.Application.Common.Models;
using ammarha.Application.Common.Results;

namespace ammarha.Application.Common.Interfaces
{
    public interface IIdentityService
    {
        Task<Result<string>> RegisterAsync(RegistrationRequest request, string role);
        Task<Result<string>> ConfirmEmailAsync(string userId, string token);
        Task<Result<string>> ResendConfirmationEmailAsync(string email);
        Task<Result<AuthResponse>> LoginAsync(AuthRequest request);
        Task<Result<AuthResponse>> RefreshTokenAsync(string token);
        Task<Result<string>> LogoutAsync(string refreshToken);
        Task<Result<string>> ForgotPasswordAsync(string email);
        Task<Result<string>> ResetPasswordAsync(ResetPasswordRequest request);
        Task<Result<AuthResponse>> SignInWithGoogleAsync(GoogleSignInRequest request, string role);
        Task<(string FullName, string? ProfilePictureUrl)> GetUserDetailsAsync(string userId);
    }
}
