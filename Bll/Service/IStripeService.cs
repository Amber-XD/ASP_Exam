using System;
using System.Collections.Generic;
using System.Text;

namespace Bll.Service
{
    public interface IStripeService
    {
        Task<string> CreateCheckoutSessionAsync(
            string userId,
            int subscriptionPlanId);

        Task ProcessCheckoutCompletedAsync(
            string eventId,
            string sessionId,
            string? paymentIntentId,
            long? amountTotal,
            string? currency,
            string? clientReferenceId);
    }

}
