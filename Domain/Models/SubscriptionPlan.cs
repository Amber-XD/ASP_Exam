using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Domain.Models
{
    public class SubscriptionPlan
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        public SubscriptionTier Tier { get; set; }

        [Range(typeof(decimal), "0", "999999")]
        public decimal Price { get; set; }

        [Range(0, 3650)]
        public int DurationDays { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<UserSubscription> UserSubscriptions { get; set; }
            = new List<UserSubscription>();
    }
}