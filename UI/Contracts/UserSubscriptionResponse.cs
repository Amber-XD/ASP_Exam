namespace UI.Contracts
{
    public class UserSubscriptionResponse
    {
        public string PlanName { get; set; } = string.Empty;

        public string Tier { get; set; } = string.Empty;

        public DateTime StartsAtUtc { get; set; }

        public DateTime EndsAtUtc { get; set; }

        public bool IsActive { get; set; }
    }

}
