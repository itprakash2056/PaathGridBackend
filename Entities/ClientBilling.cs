using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PaathGridSelfBackend.Entities
{
    [Table("ClientBilling", Schema = "Admin")]
    public class ClientBilling
    {
        public int Id { get; set; }

        [Required]
        public int SchoolId { get; set; }
        public School School { get; set; } = null!;

        [Required, MaxLength(50)]
        public string BillingPeriod { get; set; } = string.Empty; // "2081-Shrawan"

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [MaxLength(50)]
        public string PaymentStatus { get; set; } = "Pending";    // "Pending","Paid","Overdue"

        public DateTime BillingDate { get; set; }
        public DateTime? PaidDate { get; set; }

        [MaxLength(500)]
        public string? Remarks { get; set; }

        // ── Audit ──
        [MaxLength(150)] public string CreatedBy { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        [MaxLength(150)] public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}