using System;
using System.Collections.Generic;
using System.Text;
using Domain.Models;

namespace DLL.Repository
{
    public interface IMovieSessionRepository : IRepository<MovieSession>
    {
        Task<IEnumerable<MovieSession>> GetUpcomingAsync();

        Task<IEnumerable<MovieSession>> GetUpcomingByMovieIdAsync(int movieId);
    }

}
