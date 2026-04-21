using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PaathGridSelfBackend.Entities
{
    [Table("User", Schema = "Admin")]
    public class User
    {
        public int Id { get; set; }

        [Required, EmailAddress, MaxLength(150)]
        public string Email { get; set; } = string.Empty;         // Username = Email

        [Required]
        public string PasswordHash { get; set; } = string.Empty;  // BCrypt hash

        [Required]
        public UserRole Role { get; set; }                        // Enum below

        public int? SchoolId { get; set; }                        // NULL for SuperAdmin
        public School? School { get; set; }

        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
        public bool MustChangePassword { get; set; } = true;      // Force reset on 1st login

        [MaxLength(500)]
        public string? PasswordResetToken { get; set; }
        public DateTime? PasswordResetExpiry { get; set; }

        public DateTime? LastLoginAt { get; set; }

        // ── Audit ──
        [MaxLength(150)] public string CreatedBy { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        [MaxLength(150)] public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // ── Navigation ──
        public ICollection<UserPermission> Permissions { get; set; } = new List<UserPermission>();
    }

    public enum UserRole
    {
        SuperAdmin = 1,
        SchoolAdmin = 2,
        SchoolUser = 3
    }
}
