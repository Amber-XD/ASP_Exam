using Bll.Service;
using MediatR;

namespace Bll.Commands
{
    public class ProcessCheckoutCompletedHandler
        : IRequestHandler<ProcessCheckoutCompletedCommand>
    {
        private readonly IStripeService _stripeService;

        public ProcessCheckoutCompletedHandler(IStripeService stripeService)
        {
            _stripeService = stripeService;
        }

        public async Task Handle(
            ProcessCheckoutCompletedCommand request,
            CancellationToken cancellationToken)
        {
            await _stripeService.ProcessCheckoutCompletedAsync(
                request.EventId,
                request.SessionId,
                request.PaymentIntentId,
                request.AmountTotal,
                request.Currency,
                request.ClientReferenceId);
        }
    }
}
