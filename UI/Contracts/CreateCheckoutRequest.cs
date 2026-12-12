using System.ComponentModel.DataAnnotations;

namespace UI.Contracts
{
    public class CreateCheckoutRequest
    {
        [Range(1, int.MaxValue)]
        public int SubscriptionPlanId { get; set; }
    }


}
