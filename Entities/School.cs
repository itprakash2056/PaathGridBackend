using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PaathGridSelfBackend.Entities
{
    [Table("School", Schema = "Admin")]
    public class School
    {
        public int Id { get; set; }

        [Required, MaxLength(150)]
        public string SchoolName { get; set; } = string.Empty;

        [MaxLength(150)]
        public string SchoolNameNepali { get; set; } = string.Empty;

        [Required, MaxLength(250)]
        public string SchoolAddress { get; set; } = string.Empty;

        [MaxLength(250)]
        public string SchoolAddressNepali { get; set; } = string.Empty;

        [Required, MaxLength(30)]
        public string SchoolCode { get; set; } = string.Empty;    // e.g. "SCH-101"

        [Required, MaxLength(15)]
        public string SchoolPhone { get; set; } = string.Empty;   // ✅ string not int

        [MaxLength(15)]
        public string SchoolMobile { get; set; } = string.Empty;  // ✅ string not int

        [Required, EmailAddress, MaxLength(150)]
        public string ContactEmail { get; set; } = string.Empty;  // School's public email

        [MaxLength(500)]
        public string SchoolLogoPath { get; set; } = string.Empty;

        public DateTime EstablishedDate { get; set; }
        public DateTime LicenseStartDate { get; set; }
        public DateTime? LicenseEndDate { get; set; }             // null = no expiry

        [Required, MaxLength(50)]
        public string SchoolType { get; set; } = string.Empty;   // "Public","Private","Community"

        [Required]
        public int DatabaseId { get; set; }                       // 101, 102 ...

        [Required, MaxLength(100)]
        public string DatabaseName { get; set; } = string.Empty; // "School_101"

        public bool IsActive { get; set; } = true;

        // ── Audit ──
        [MaxLength(150)] public string CreatedBy { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        [MaxLength(150)] public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // ── Navigation ──
        public ICollection<SchoolModule> SchoolModules { get; set; } = new List<SchoolModule>();
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
