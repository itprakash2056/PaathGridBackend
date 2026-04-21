using PaathGridSelfBackend.Entities;
using System.ComponentModel.DataAnnotations;

namespace PaathGridSelfBackend.DTOs
{
    public class CreateUserDto
    {
        [Required, EmailAddress, MaxLength(150)]
        public string Email { get; set; } = string.Empty;
        [Required, MaxLength(100)]
        public string FullName { get; set; } = string.Empty;
        [Required]
        public UserRole Role { get; set; }
        public int? SchoolId { get; set; }
        public List<UserPermissionDto> Permissions { get; set; } = new();
    }

}
