using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PaathGridSelfBackend.Entities
{
    [Table("SchoolModule", Schema = "Admin")]
    public class SchoolModule
    {
        public int Id { get; set; }

        [Required]
        public int SchoolId { get; set; }
        public School School { get; set; } = null!;

        [Required, MaxLength(100)]
        public string ModuleName { get; set; } = string.Empty;   // "Attendance","Exam","Fee","Library"

        [MaxLength(200)]
        public string ModuleNameNepali { get; set; } = string.Empty;

        public bool IsEnabled { get; set; } = true;

        // ── Audit ──
        [MaxLength(150)] public string CreatedBy { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
