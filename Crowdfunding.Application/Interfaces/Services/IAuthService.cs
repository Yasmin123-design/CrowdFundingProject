

using Crowdfunding.Application.DTOs.Auth;

namespace Crowdfunding.Application.Interfaces.Services
{
    public interface IAuthService
    {
        Task<(bool Succeeded, string Message)> RegisterAsync(RegisterDto dto);
        Task<(bool Succeeded, string TokenOrMessage)> LoginAsync(LoginDto dto);
        Task<(bool Succeeded, string Message)> ForgetPasswordAsync(ForgetPasswordDto dto);
        Task<(bool Succeeded, string Message)> ResetPasswordAsync(ResetPasswordDto dto);
    }
}
