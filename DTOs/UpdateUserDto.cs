using System.ComponentModel.DataAnnotations;

namespace PaathGridSelfBackend.DTOs
{
    public class UpdateUserDto
    {
        [Required, MaxLength(100)]
        public string FullName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public List<UserPermissionDto> Permissions { get; set; } = new();
    }
}
