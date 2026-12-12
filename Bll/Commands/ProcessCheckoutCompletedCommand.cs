using MediatR;

namespace Bll.Commands
{
    public class ProcessCheckoutCompletedCommand : IRequest
    {
        public string EventId { get; set; }
        public string SessionId { get; set; }
        public string? PaymentIntentId { get; set; }
        public long? AmountTotal { get; set; }
        public string? Currency { get; set; }
        public string? ClientReferenceId { get; set; }

        public ProcessCheckoutCompletedCommand(
            string eventId,
            string sessionId,
            string? paymentIntentId,
            long? amountTotal,
            string? currency,
            string? clientReferenceId)
        {
            EventId = eventId;
            SessionId = sessionId;
            PaymentIntentId = paymentIntentId;
            AmountTotal = amountTotal;
            Currency = currency;
            ClientReferenceId = clientReferenceId;
        }
    }
}
