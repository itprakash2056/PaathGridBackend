using System.ComponentModel.DataAnnotations;

namespace PaathGridSelfBackend.DTOs
{
    public class CreateBillingDto
    {
        [Required]
        public int SchoolId { get; set; }
        [Required]
        public string BillingPeriod { get; set; } = string.Empty;
        [Required]
        public decimal Amount { get; set; }
        public DateTime BillingDate { get; set; }
        public string? Remarks { get; set; }
    }
}
