using System.ComponentModel.DataAnnotations;

namespace Domain.Models
{
    public class UserSubscription
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        public int SubscriptionPlanId { get; set; }

        public DateTime StartsAtUtc { get; set; }

        public DateTime EndsAtUtc { get; set; }

        public DateTime CreatedAtUtc { get; set; }

        public SubscriptionPlan SubscriptionPlan { get; set; } = null!;
    }
}