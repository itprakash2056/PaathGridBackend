using System.ComponentModel.DataAnnotations;

namespace PaathGridSelfBackend.DTOs
{
    public class CreateSchoolDto
    {
        [Required, MaxLength(150)]
        public string SchoolName { get; set; } = string.Empty;
        [MaxLength(150)]
        public string SchoolNameNepali { get; set; } = string.Empty;
        [Required, MaxLength(250)]
        public string SchoolAddress { get; set; } = string.Empty;
        [MaxLength(250)]
        public string SchoolAddressNepali { get; set; } = string.Empty;
        [Required, MaxLength(30)]
        public string SchoolCode { get; set; } = string.Empty;
        [Required, MaxLength(15)]
        public string SchoolPhone { get; set; } = string.Empty;
        [MaxLength(15)]
        public string SchoolMobile { get; set; } = string.Empty;
        [Required, EmailAddress, MaxLength(150)]
        public string ContactEmail { get; set; } = string.Empty;
        public DateTime EstablishedDate { get; set; }
        public DateTime LicenseStartDate { get; set; }
        public DateTime? LicenseEndDate { get; set; }
        [Required, MaxLength(50)]
        public string SchoolType { get; set; } = string.Empty;
        [Required]
        public int DatabaseId { get; set; }
        [Required, MaxLength(100)]
        public string DatabaseName { get; set; } = string.Empty;
        public List<string> EnabledModules { get; set; } = new();  // ["Fee","Exam","Attendance"]

        // Admin user to create for this school
        [Required, EmailAddress]
        public string AdminEmail { get; set; } = string.Empty;
        [Required, MaxLength(100)]
        public string AdminFullName { get; set; } = string.Empty;
    }
}
