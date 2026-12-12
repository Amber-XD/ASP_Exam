
using System.Data;
using Bll.Service;
using DLL.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Stripe;
using Stripe.Checkout;
using Domain.Enums;
using Domain.Models;

namespace UI.Services
{
    public class StripeService : IStripeService
    {
        private readonly AppDbContext _context;
        private readonly StripeClient _stripeClient;
        private readonly ILogger<StripeService> _logger;

        public StripeService(
            AppDbContext context,
            StripeClient stripeClient,
            ILogger<StripeService> logger)
        {
            _context = context;
            _stripeClient = stripeClient;
            _logger = logger;
        }

        public async Task<string> CreateCheckoutSessionAsync(
            string userId,
            int subscriptionPlanId)
        {
            var plan = await _context.SubscriptionPlans
                .FirstOrDefaultAsync(p =>
                    p.Id == subscriptionPlanId &&
                    p.IsActive &&
                    p.Tier != SubscriptionTier.Free);

            if (plan == null)
            {
                throw new InvalidOperationException(
                    "Subscription plan not found or unavailable.");
            }

            var currentSubscription = await _context.UserSubscriptions
                .FirstOrDefaultAsync(s => s.UserId == userId);

            if (currentSubscription != null &&
                currentSubscription.EndsAtUtc > DateTime.UtcNow)
            {
                var currentPlan = await _context.SubscriptionPlans
                    .FirstOrDefaultAsync(p =>
                        p.Id == currentSubscription.SubscriptionPlanId);

                if (currentPlan != null && 
                        plan.Tier < currentPlan.Tier)
                {
                    throw new InvalidOperationException(
                        "You cannot downgrade your subscription while it is active.");
                }
            }

            var options = new SessionCreateOptions
            {
                Mode = "payment",

                SuccessUrl = "http://localhost:5173/subscription/success?session_id={CHECKOUT_SESSION_ID}",
                CancelUrl = "http://localhost:5173/subscription/cancel",

                ClientReferenceId = userId,

                LineItems = new List<SessionLineItemOptions>
                {
                    new()
                    {
                        Quantity = 1,
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            Currency = "pln",
                            UnitAmount = (long)(plan.Price * 100),
                            ProductData = new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = $"{plan.Name} Subscription"
                            }
                        }
                    }
                },

                Metadata = new Dictionary<string, string>
                {
                    ["UserId"] = userId,
                    ["SubscriptionPlanId"] = plan.Id.ToString()
                }
            };

            var service = new SessionService(_stripeClient);
            var session = await service.CreateAsync(options);

            var transaction = new PaymentTransaction
            {
                UserId = userId,
                SubscriptionPlanId = plan.Id,
                StripeSessionId = session.Id,
                Amount = plan.Price,
                Currency = "pln",
                Status = "Pending",
                CreatedAtUtc = DateTime.UtcNow
            };

            _context.PaymentTransactions.Add(transaction);
            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Stripe checkout session created for user {UserId}, plan {PlanId}, session {SessionId}",
                userId,
                plan.Id,
                session.Id);

            return session.Url;
        }

        public async Task ProcessCheckoutCompletedAsync(
            string eventId,
            string sessionId,
            string? paymentIntentId,
            long? amountTotal,
            string? currency,
            string? clientReferenceId)
        {
            await using var dbTransaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            var transaction = await _context.PaymentTransactions
                .FirstOrDefaultAsync(p => p.StripeSessionId == sessionId);

            if (transaction == null)
            {
                _logger.LogWarning(
                    "Payment transaction not found for Stripe session {SessionId}",
                    sessionId);

                throw new InvalidOperationException(
                    "Payment transaction not found.");
            }

            if (transaction.StripeSessionId != sessionId)
            {
                _logger.LogWarning(
                    "Stripe session ID mismatch for payment transaction {TransactionId}",
                    transaction.Id);

                throw new InvalidOperationException(
                    "Stripe session does not match the payment transaction.");
            }

            if (string.IsNullOrEmpty(clientReferenceId) ||
                transaction.UserId != clientReferenceId)
            {
                _logger.LogWarning(
                    "Stripe session ownership validation failed for session {SessionId}",
                    sessionId);

                throw new InvalidOperationException(
                    "Stripe session user does not match the payment transaction.");
            }

            if (transaction.Status == "Paid" ||
                transaction.StripeEventId != null)
            {
                _logger.LogInformation(
                    "Stripe session {SessionId} has already been processed.",
                    sessionId);

                return;
            }

            var expectedAmount = (long)(transaction.Amount * 100);

            if (amountTotal != expectedAmount ||
                !string.Equals(
                    currency,
                    transaction.Currency,
                    StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogWarning(
                    "Payment validation failed for Stripe session {SessionId}",
                    sessionId);

                throw new InvalidOperationException(
                    "Payment amount or currency does not match.");
            }

            var plan = await _context.SubscriptionPlans
                .FirstOrDefaultAsync(p =>
                    p.Id == transaction.SubscriptionPlanId);

            if (plan == null)
            {
                throw new InvalidOperationException(
                    "Subscription plan not found.");
            }

            var now = DateTime.UtcNow;

            var userSubscription = await _context.UserSubscriptions
                .FirstOrDefaultAsync(s => s.UserId == transaction.UserId);

            DateTime startsAt = now;

            if (userSubscription != null &&
                userSubscription.EndsAtUtc > now &&
                userSubscription.SubscriptionPlanId == plan.Id)
            {
                startsAt = userSubscription.EndsAtUtc;
            }

            var endsAt = startsAt.AddDays(plan.DurationDays);

            if (userSubscription == null)
            {
                userSubscription = new UserSubscription
                {
                    UserId = transaction.UserId,
                    SubscriptionPlanId = plan.Id,
                    StartsAtUtc = startsAt,
                    EndsAtUtc = endsAt,
                    CreatedAtUtc = now
                };

                _context.UserSubscriptions.Add(userSubscription);
            }
            else
            {
                userSubscription.SubscriptionPlanId = plan.Id;
                userSubscription.StartsAtUtc = startsAt;
                userSubscription.EndsAtUtc = endsAt;
            }

            transaction.Status = "Paid";
            transaction.StripePaymentIntentId = paymentIntentId;
            transaction.StripeEventId = eventId;
            transaction.ProcessedAtUtc = now;

            await _context.SaveChangesAsync();
            await dbTransaction.CommitAsync();

            _logger.LogInformation(
                "Subscription activated for user {UserId}. Plan: {PlanId}. Valid until: {EndsAtUtc}",
                transaction.UserId,
                plan.Id,
                endsAt);
        }
    }
}
