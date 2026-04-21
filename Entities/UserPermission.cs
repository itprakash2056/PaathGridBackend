using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PaathGridSelfBackend.Entities
{
    [Table("UserPermission", Schema = "Admin")]
    public class UserPermission
    {
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        [Required, MaxLength(100)]
        public string ModuleName { get; set; } = string.Empty;   // "Fee","Exam","Attendance"

        [Required, MaxLength(100)]
        public string MenuName { get; set; } = string.Empty;     // "FeeCollection","FeeReport"

        public bool CanView { get; set; }
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }

        // ── Audit ──
        [MaxLength(150)] public string CreatedBy { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
