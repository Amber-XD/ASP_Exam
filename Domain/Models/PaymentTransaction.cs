using System.ComponentModel.DataAnnotations;

namespace Domain.Models
{
    public class PaymentTransaction
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        public int SubscriptionPlanId { get; set; }

        [Required]
        [StringLength(255)]
        public string StripeSessionId { get; set; } = string.Empty;

        [StringLength(255)]
        public string? StripePaymentIntentId { get; set; }

        [Range(typeof(decimal), "0", "999999")]
        public decimal Amount { get; set; }

        [Required]
        [StringLength(3)]
        public string Currency { get; set; } = "pln";

        [Required]
        [StringLength(30)]
        public string Status { get; set; } = "Pending";

        public DateTime CreatedAtUtc { get; set; }

        public DateTime? ProcessedAtUtc { get; set; }

        [StringLength(255)]
        public string? StripeEventId { get; set; }
    }
}