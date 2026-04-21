using System.ComponentModel.DataAnnotations;

namespace PaathGridSelfBackend.DTOs
{
    public class UpdateSchoolDto
    {
        [Required, MaxLength(150)]
        public string SchoolName { get; set; } = string.Empty;
        [MaxLength(150)]
        public string SchoolNameNepali { get; set; } = string.Empty;
        [Required, MaxLength(250)]
        public string SchoolAddress { get; set; } = string.Empty;
        [MaxLength(250)]
        public string SchoolAddressNepali { get; set; } = string.Empty;
        [Required, MaxLength(15)]
        public string SchoolPhone { get; set; } = string.Empty;
        [MaxLength(15)]
        public string SchoolMobile { get; set; } = string.Empty;
        [Required, EmailAddress, MaxLength(150)]
        public string ContactEmail { get; set; } = string.Empty;
        public DateTime? LicenseEndDate { get; set; }
        [Required, MaxLength(50)]
        public string SchoolType { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
