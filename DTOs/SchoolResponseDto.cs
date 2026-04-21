namespace PaathGridSelfBackend.DTOs
{
    public class SchoolResponseDto
    {
        public int Id { get; set; }
        public string SchoolName { get; set; } = string.Empty;
        public string SchoolNameNepali { get; set; } = string.Empty;
        public string SchoolAddress { get; set; } = string.Empty;
        public string SchoolCode { get; set; } = string.Empty;
        public string SchoolPhone { get; set; } = string.Empty;
        public string SchoolMobile { get; set; } = string.Empty;
        public string ContactEmail { get; set; } = string.Empty;
        public string SchoolLogoPath { get; set; } = string.Empty;
        public string SchoolType { get; set; } = string.Empty;
        public int DatabaseId { get; set; }
        public string DatabaseName { get; set; } = string.Empty;
        public DateTime LicenseStartDate { get; set; }
        public DateTime? LicenseEndDate { get; set; }
        public bool IsActive { get; set; }
        public List<string> EnabledModules { get; set; } = new();
        public DateTime CreatedAt { get; set; }
    }
}
