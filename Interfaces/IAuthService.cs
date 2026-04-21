using PaathGridSelfBackend.DTOs;

namespace PaathGridSelfBackend.Interfaces
{
    public interface IAuthService
    {
        Task<ApiResponse<LoginResponseDto>> LoginAsync(LoginRequestDto dto);
        Task<ApiResponse<string>> ChangePasswordAsync(int userId, ChangePasswordDto dto);
        Task<ApiResponse<string>> ForgotPasswordAsync(ForgotPasswordDto dto);
        Task<ApiResponse<string>> ResetPasswordAsync(ResetPasswordDto dto);
        Task<ApiResponse<LoginResponseDto>> RefreshTokenAsync(string refreshToken);
    }
}
