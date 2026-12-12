
using System.Security.Claims;
using AutoMapper;
using Bll.Service;
using Bll.Queries;
using Bll.Commands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Stripe;
using Stripe.Checkout;
using UI.Configuration;
using UI.Contracts;

namespace UI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SubscriptionController : ControllerBase
    {
        private readonly IStripeService _stripeService;
        private readonly ISubscriptionService _subscriptionService;
        private readonly StripeSettings _stripeSettings;
        private readonly ILogger<SubscriptionController> _logger;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;

        public SubscriptionController(
            IStripeService stripeService,
            ISubscriptionService subscriptionService,
            IOptions<StripeSettings> stripeSettings,
            ILogger<SubscriptionController> logger,
            IMapper mapper,
            IMediator mediator)
        {
            _stripeService = stripeService;
            _subscriptionService = subscriptionService;
            _stripeSettings = stripeSettings.Value;
            _logger = logger;
            _mapper = mapper;
            _mediator = mediator;
        }

        [HttpGet("plans")]
        [AllowAnonymous]
        public async Task<IActionResult> GetPlans()
        {
            var plans = await _mediator.Send(
                new GetSubscriptionPlansQuery());

            var response = _mapper.Map<List<SubscriptionPlanResponse>>(plans);

            return Ok(response);
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetMySubscription()
        {
            var userId = User.FindFirstValue("sub");

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var subscription = await _subscriptionService
                .GetUserSubscriptionAsync(userId);

            if (subscription == null ||
                subscription.EndsAtUtc <= DateTime.UtcNow)
            {
                return Ok(new UserSubscriptionResponse
                {
                    PlanName = "Free",
                    Tier = "Free",
                    StartsAtUtc = DateTime.UtcNow,
                    EndsAtUtc = DateTime.UtcNow,
                    IsActive = true
                });
            }

            var response = _mapper.Map<UserSubscriptionResponse>(subscription);

            return Ok(response);
        }

        [HttpGet("movies")]
        public async Task<IActionResult> GetAccessibleMovies()
        {
            var userId = User.FindFirstValue("sub");

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var movies = await _subscriptionService
                .GetAccessibleMoviesAsync(userId);

            var response = _mapper.Map<List<AccessibleMovieResponse>>(movies);

            return Ok(response);
        }

        [HttpGet("movies/{id:int}/watch")]
        public async Task<IActionResult> WatchMovie(int id)
        {
            var userId = User.FindFirstValue("sub");

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var movie = await _subscriptionService
                .GetAccessibleMovieAsync(userId, id);

            if (movie == null)
            {
                _logger.LogWarning(
                    "User {UserId} attempted to access movie {MovieId} without permission.",
                    userId,
                    id);

                return NotFound(new
                {
                    message = "Movie not found or you do not have access to it."
                });
            }

            _logger.LogInformation(
                "User {UserId} accessed movie {MovieId}.",
                userId,
                id);

            var response = new MovieAccessResponse
            {
                MovieId = movie.Id,
                MovieName = movie.Name,
                MovieUrl = movie.MovieUrl
            };

            return Ok(response);
        }

        [HttpPost("checkout")]
        public async Task<IActionResult> CreateCheckout(
            [FromBody] CreateCheckoutRequest request)
        {
            var userId = User.FindFirstValue("sub");

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            try
            {
                var checkoutUrl = await _stripeService.CreateCheckoutSessionAsync(
                    userId,
                    request.SubscriptionPlanId);

                return Ok(new CheckoutResponse
                {
                    CheckoutUrl = checkoutUrl
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("webhook")]
        [AllowAnonymous]
        public async Task<IActionResult> HandleWebhook()
        {
            var json = await new StreamReader(Request.Body).ReadToEndAsync();

            var signature = Request.Headers["Stripe-Signature"].ToString();

            Stripe.Event stripeEvent;

            try
            {
                stripeEvent = EventUtility.ConstructEvent(
                    json,
                    signature,
                    _stripeSettings.WebhookSecret);
            }
            catch (StripeException ex)
            {
                _logger.LogWarning(
                    ex,
                    "Invalid Stripe webhook signature.");

                return BadRequest();
            }

            if (stripeEvent.Type != "checkout.session.completed")
            {
                return Ok();
            }

            var session = stripeEvent.Data.Object as Session;

            if (session == null)
            {
                _logger.LogWarning(
                    "Stripe checkout session object is missing.");

                return BadRequest();
            }

            if (session.PaymentStatus != "paid")
            {
                _logger.LogInformation(
                    "Stripe session {SessionId} is not paid yet.",
                    session.Id);

                return Ok();
            }

            try
            {
                await _mediator.Send(
                    new ProcessCheckoutCompletedCommand(
                        stripeEvent.Id,
                        session.Id,
                        session.PaymentIntentId,
                        session.AmountTotal,
                        session.Currency,
                        session.ClientReferenceId));

                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to process Stripe checkout session {SessionId}.",
                    session.Id);

                return StatusCode(500);
            }
        }
    }
}
