using System;
using System.Collections.Generic;
using System.Text;
using DLL.Context;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace DLL.Repository
{
    public class MovieSessionRepository(AppDbContext context)
        : IMovieSessionRepository
    {
        public async Task<IEnumerable<MovieSession>> GetAllAsync()
        {
            return await context.MovieSessions
                .AsNoTracking()
                .Include(s => s.Movie)
                .ToListAsync();
        }

        public async Task<MovieSession?> GetByIdAsync(int id)
        {
            return await context.MovieSessions
                .Include(s => s.Movie)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task CreateAsync(MovieSession entity)
        {
            await context.MovieSessions.AddAsync(entity);
        }


        public async Task UpdateAsync(MovieSession entity, string userId)
        {
            var existingSession = await context.MovieSessions
                .FirstOrDefaultAsync(s => s.Id == entity.Id);

            if (existingSession == null)
                return;

            existingSession.MovieId = entity.MovieId;
            existingSession.StartsAt = entity.StartsAt;
            existingSession.HallName = entity.HallName;
            existingSession.Price = entity.Price;
            existingSession.AvailableSeats = entity.AvailableSeats;
        }

        public Task DeleteAsync(MovieSession entity)
        {
            context.MovieSessions.Remove(entity);
            return Task.CompletedTask;
        }


        public async Task<IEnumerable<MovieSession>> GetUpcomingAsync()
        {
            return await context.MovieSessions
                .AsNoTracking()
                .Include(s => s.Movie)
                .Where(s => s.StartsAt > DateTimeOffset.UtcNow)
                .OrderBy(s => s.StartsAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<MovieSession>> GetUpcomingByMovieIdAsync(int movieId)
        {
            return await context.MovieSessions
                .AsNoTracking()
                .Include(s => s.Movie)
                .Where(s => s.MovieId == movieId &&
                            s.StartsAt > DateTimeOffset.UtcNow)
                .OrderBy(s => s.StartsAt)
                .ToListAsync();
        }

        public async Task SaveChangesAsync()
        {
            await context.SaveChangesAsync();
        }
    }

}
