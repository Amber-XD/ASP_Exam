using System;
using System.Collections.Generic;
using System.Text;
using DLL.Context;
using Domain.Enums;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Bll.Service
{
    public class SubscriptionService : ISubscriptionService
    {
        private readonly AppDbContext _context;

        public SubscriptionService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<SubscriptionPlan>> GetActivePlansAsync()
        {
            return await _context.SubscriptionPlans
                .AsNoTracking()
                .Where(p => p.IsActive)
                .OrderBy(p => p.Tier)
                .ToListAsync();
        }

        public async Task<UserSubscription?> GetUserSubscriptionAsync(string userId)
        {
            return await _context.UserSubscriptions
                .AsNoTracking()
                .Include(s => s.SubscriptionPlan)
                .FirstOrDefaultAsync(s => s.UserId == userId);
        }

        public async Task<IReadOnlyList<Movie>> GetAccessibleMoviesAsync(string userId)
        {
            var currentSubscription = await _context.UserSubscriptions
                .AsNoTracking()
                .FirstOrDefaultAsync(s =>
                    s.UserId == userId &&
                    s.EndsAtUtc > DateTime.UtcNow);

            var userTier = SubscriptionTier.Free;

            if (currentSubscription != null)
            {
                var plan = await _context.SubscriptionPlans
                    .AsNoTracking()
                    .FirstOrDefaultAsync(p =>
                        p.Id == currentSubscription.SubscriptionPlanId);

                if (plan != null)
                    userTier = plan.Tier;
            }

            return await _context.Movies
                .AsNoTracking()
                .Where(m =>
                    m.IsPublished &&
                    m.RequiredSubscriptionTier <= userTier)
                .OrderBy(m => m.Name)
                .ToListAsync();
        }

        public async Task<bool> HasAccessToMovieAsync(string userId, int movieId)
        {
            var movie = await _context.Movies
                .AsNoTracking()
                .FirstOrDefaultAsync(m =>
                    m.Id == movieId &&
                    m.IsPublished);

            if (movie == null)
                return false;

            var currentSubscription = await _context.UserSubscriptions
                .AsNoTracking()
                .FirstOrDefaultAsync(s =>
                    s.UserId == userId &&
                    s.EndsAtUtc > DateTime.UtcNow);

            var userTier = SubscriptionTier.Free;

            if (currentSubscription != null)
            {
                var plan = await _context.SubscriptionPlans
                    .AsNoTracking()
                    .FirstOrDefaultAsync(p =>
                        p.Id == currentSubscription.SubscriptionPlanId);

                if (plan != null)
                    userTier = plan.Tier;
            }

            return userTier >= movie.RequiredSubscriptionTier;
        }

        public async Task<Movie?> GetAccessibleMovieAsync(string userId, int movieId)
        {
            var hasAccess = await HasAccessToMovieAsync(userId, movieId);

            if (!hasAccess)
                return null;

            return await _context.Movies
                .AsNoTracking()
                .FirstOrDefaultAsync(m =>
                    m.Id == movieId &&
                    m.IsPublished);
        }

    }

}
