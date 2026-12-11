using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using Bll.DTO;
using DLL.Repository;
using Domain.Models;

namespace Bll.Service
{
    public class MovieSessionService(
        IMovieSessionRepository _sessionRepository,
        IMovieRepository _movieRepository,
        IMapper _mapper) : IMovieSessionService
    {
        public async Task<List<MovieSessionDto>> GetUpcomingSessionsAsync()
        {
            var sessions = await _sessionRepository.GetUpcomingAsync();

            return _mapper.Map<List<MovieSessionDto>>(sessions);
        }

        public async Task<List<MovieSessionDto>>
            GetUpcomingSessionsByMovieIdAsync(int movieId)
        {
            var movie = await _movieRepository.GetByIdAsync(movieId);

            if (movie == null)
                throw new KeyNotFoundException("Movie not found.");

            var sessions =
                await _sessionRepository.GetUpcomingByMovieIdAsync(movieId);

            return _mapper.Map<List<MovieSessionDto>>(sessions);
        }

        public async Task<MovieSessionDto?> GetSessionByIdAsync(int id)
        {
            var session = await _sessionRepository.GetByIdAsync(id);

            if (session == null)
                return null;

            return _mapper.Map<MovieSessionDto>(session);
        }

        public async Task<MovieSessionDto> CreateSessionAsync(
            MovieSession session)
        {
            ValidateSession(session);

            var movie = await _movieRepository.GetByIdAsync(session.MovieId);

            if (movie == null)
                throw new KeyNotFoundException("Movie not found.");

            session.Movie = movie;

            await _sessionRepository.CreateAsync(session);
            await _sessionRepository.SaveChangesAsync();

            return _mapper.Map<MovieSessionDto>(session);
        }

        public async Task<MovieSessionDto?> UpdateSessionAsync(
            int id,
            MovieSession updatedSession)
        {
            var existingSession =
                await _sessionRepository.GetByIdAsync(id);

            if (existingSession == null)
                return null;

            ValidateSession(updatedSession);

            var movie = await _movieRepository.GetByIdAsync(
                updatedSession.MovieId);

            if (movie == null)
                throw new KeyNotFoundException("Movie not found.");

            existingSession.MovieId = updatedSession.MovieId;
            existingSession.Movie = movie;
            existingSession.StartsAt = updatedSession.StartsAt;
            existingSession.HallName = updatedSession.HallName.Trim();
            existingSession.Price = updatedSession.Price;
            existingSession.AvailableSeats = updatedSession.AvailableSeats;

            await _sessionRepository.SaveChangesAsync();

            return _mapper.Map<MovieSessionDto>(existingSession);
        }

        public async Task<bool> DeleteSessionAsync(int id)
        {
            var session = await _sessionRepository.GetByIdAsync(id);

            if (session == null)
                return false;

            await _sessionRepository.DeleteAsync(session);
            await _sessionRepository.SaveChangesAsync();

            return true;
        }

        private static void ValidateSession(MovieSession session)
        {
            if (session.StartsAt <= DateTimeOffset.UtcNow)
                throw new ArgumentException(
                    "Session start time must be in the future.");

            if (string.IsNullOrWhiteSpace(session.HallName))
                throw new ArgumentException(
                    "Hall name cannot be empty.");

            if (session.Price < 0)
                throw new ArgumentException(
                    "Price cannot be negative.");

            if (session.AvailableSeats < 0)
                throw new ArgumentException(
                    "Available seats cannot be negative.");
        }
    }

}
