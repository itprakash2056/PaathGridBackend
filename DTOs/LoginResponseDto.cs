namespace PaathGridSelfBackend.DTOs
{
    public class LoginResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public int? SchoolId { get; set; }
        public string? SchoolName { get; set; }
        public bool MustChangePassword { get; set; }
        public DateTime TokenExpiry { get; set; }
    }

}
