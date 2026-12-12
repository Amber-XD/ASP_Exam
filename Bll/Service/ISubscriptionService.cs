using Domain.Models;

namespace Bll.Service
{
    public interface ISubscriptionService
    {
        Task<IReadOnlyList<SubscriptionPlan>> GetActivePlansAsync();

        Task<UserSubscription?> GetUserSubscriptionAsync(string userId);

        Task<IReadOnlyList<Movie>> GetAccessibleMoviesAsync(string userId);

        Task<bool> HasAccessToMovieAsync(string userId, int movieId);

        Task<Movie?> GetAccessibleMovieAsync(string userId, int movieId);

    }
}