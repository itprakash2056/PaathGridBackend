namespace PaathGridSelfBackend.DTOs
{

    public class BillingResponseDto
    {
        public int Id { get; set; }
        public int SchoolId { get; set; }
        public string SchoolName { get; set; } = string.Empty;
        public string BillingPeriod { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string PaymentStatus { get; set; } = string.Empty;
        public DateTime BillingDate { get; set; }
        public DateTime? PaidDate { get; set; }
        public string? Remarks { get; set; }
    }
}
