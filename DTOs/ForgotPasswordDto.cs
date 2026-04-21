using System.ComponentModel.DataAnnotations;

namespace PaathGridSelfBackend.DTOs
{
    public class ForgotPasswordDto
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}
