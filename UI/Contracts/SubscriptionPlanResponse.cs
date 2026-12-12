namespace UI.Contracts
{
    public class SubscriptionPlanResponse
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Tier { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int DurationDays { get; set; }
    }
}