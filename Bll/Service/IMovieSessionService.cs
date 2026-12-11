using System;
using System.Collections.Generic;
using System.Text;
using Bll.DTO;
using Domain.Models;

namespace Bll.Service
{
    public interface IMovieSessionService
    {
        Task<List<MovieSessionDto>> GetUpcomingSessionsAsync();

        Task<List<MovieSessionDto>> GetUpcomingSessionsByMovieIdAsync(
            int movieId);

        Task<MovieSessionDto?> GetSessionByIdAsync(int id);

        Task<MovieSessionDto> CreateSessionAsync(MovieSession session);

        Task<MovieSessionDto?> UpdateSessionAsync(
            int id,
            MovieSession updatedSession);

        Task<bool> DeleteSessionAsync(int id);
    }

}
