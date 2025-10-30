

using Crowdfunding.Application.DTOs.Auth;

namespace Crowdfunding.Application.Interfaces.Services
{
    public interface IAuthService
    {
        Task<(bool Succeeded, string Message)> RegisterAsync(RegisterDto dto);
        Task<(bool Succeeded, string TokenOrMessage)> LoginAsync(LoginDto dto);
        Task<(bool Succeeded, string Message)> ForgetPasswordAsync(ForgetPasswordDto dto);
        Task<(bool Succeeded, string Message)> ResetPasswordAsync(ResetPasswordDto dto);
        Task<(bool Succeeded, UserProfileDto? Profile, string Message)> GetCurrentUserProfileAsync(string userId);
        Task<(bool Succeeded, string Message)> UpdateUserProfileAsync(string userId, UpdateUserProfileDto dto);
        Task<(bool Succeeded, string Message)> ChangePasswordAsync(string userId, ChangePasswordDto dto);

    }
}
