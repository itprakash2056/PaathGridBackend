using PaathGridSelfBackend.DTOs;
using PaathGridSelfBackend.Interfaces;

namespace PaathGridSelfBackend.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly IJwtService _jwt;
        private readonly IEmailService _email;
        private readonly IConfiguration _config;

        public AuthService(IUserRepository userRepo, IJwtService jwt,
                           IEmailService email, IConfiguration config)
        {
            _userRepo = userRepo;
            _jwt = jwt;
            _email = email;
            _config = config;
        }



        public async Task<ApiResponse<LoginResponseDto>> LoginAsync(LoginRequestDto dto)
        {
            var user = await _userRepo.GetByEmailAsync(dto.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return ApiResponse<LoginResponseDto>.Fail("Invalid email or password.");

            if (!user.IsActive)
                return ApiResponse<LoginResponseDto>.Fail("Account is deactivated. Contact Super Admin.");

            // Update last login
            user.LastLoginAt = DateTime.UtcNow;
            await _userRepo.UpdateAsync(user);

            var (token, refresh) = _jwt.GenerateTokenPair(user);

            var response = new LoginResponseDto
            {
                Token = token,
                RefreshToken = refresh,
                Email = user.Email,
                FullName = user.FullName,
                Role = user.Role.ToString(),
                SchoolId = user.SchoolId,
                SchoolName = user.School?.SchoolName,
                MustChangePassword = user.MustChangePassword,
                TokenExpiry = DateTime.UtcNow.AddMinutes(
                    int.Parse(_config["Jwt:ExpiryMinutes"] ?? "60"))
            };

            return ApiResponse<LoginResponseDto>.Ok(response,
                user.MustChangePassword ? "Login successful. Please change your password." : "Login successful.");
        }

        public async Task<ApiResponse<string>> ChangePasswordAsync(int userId, ChangePasswordDto dto)
        {
            var user = await _userRepo.GetByIdAsync(userId);
            if (user == null) return ApiResponse<string>.Fail("User not found.");

            if (!BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.PasswordHash))
                return ApiResponse<string>.Fail("Current password is incorrect.");

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            user.MustChangePassword = false;
            user.UpdatedAt = DateTime.UtcNow;
            await _userRepo.UpdateAsync(user);

            return ApiResponse<string>.Ok("Password changed successfully.");
        }

        public async Task<ApiResponse<string>> ForgotPasswordAsync(ForgotPasswordDto dto)
        {
            var user = await _userRepo.GetByEmailAsync(dto.Email);
            // Always return success to prevent email enumeration
            if (user == null)
                return ApiResponse<string>.Ok("If that email exists, a reset link has been sent.");

            user.PasswordResetToken = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");
            user.PasswordResetExpiry = DateTime.UtcNow.AddHours(2);
            await _userRepo.UpdateAsync(user);

            var resetLink = $"{_config["AppSettings:FrontendUrl"]}/reset-password?token={user.PasswordResetToken}&email={user.Email}";
            await _email.SendPasswordResetEmailAsync(user.Email, resetLink, user.School?.SchoolName ?? "PaathGrid");

            return ApiResponse<string>.Ok("If that email exists, a reset link has been sent.");
        }

        public async Task<ApiResponse<string>> ResetPasswordAsync(ResetPasswordDto dto)
        {
            var user = await _userRepo.GetByEmailAsync(dto.Email);
            if (user == null
                || user.PasswordResetToken != dto.Token
                || user.PasswordResetExpiry < DateTime.UtcNow)
                return ApiResponse<string>.Fail("Invalid or expired reset token.");

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            user.PasswordResetToken = null;
            user.PasswordResetExpiry = null;
            user.MustChangePassword = false;
            user.UpdatedAt = DateTime.UtcNow;
            await _userRepo.UpdateAsync(user);

            return ApiResponse<string>.Ok("Password reset successfully. Please login.");
        }

        public async Task<ApiResponse<LoginResponseDto>> RefreshTokenAsync(string refreshToken)
        {
            // In production: store refresh tokens in DB and validate here
            // For now, returning fail — implement refresh token table as needed
            return ApiResponse<LoginResponseDto>.Fail("Refresh token invalid. Please login again.");
        }
    }
}