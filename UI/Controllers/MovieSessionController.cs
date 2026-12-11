using AutoMapper;
using Bll.Service;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;
using UI.Contracts;

namespace UI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovieSessionController(
        IMovieSessionService _sessionService,
        IMapper _mapper,
        ILogger<MovieSessionController> _logger) : ControllerBase
    {
        // GET: api/MovieSession
        [HttpGet]
        public async Task<ActionResult<List<MovieSessionResponse>>> GetAll()
        {
            var sessions =
                await _sessionService.GetUpcomingSessionsAsync();

            var response =
                _mapper.Map<List<MovieSessionResponse>>(sessions);

            _logger.LogInformation(
                "Retrieved {Count} upcoming movie sessions.",
                response.Count);

            return Ok(response);
        }

        // GET: api/MovieSession/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<MovieSessionResponse>> GetById(int id)
        {
            var session =
                await _sessionService.GetSessionByIdAsync(id);

            if (session == null)
            {
                _logger.LogWarning(
                    "Movie session {SessionId} was not found.",
                    id);

                return NotFound("Movie session not found.");
            }

            var response =
                _mapper.Map<MovieSessionResponse>(session);

            return Ok(response);
        }

        // GET: api/MovieSession/movie/5
        [HttpGet("movie/{movieId:int}")]
        public async Task<ActionResult<List<MovieSessionResponse>>>
            GetByMovieId(int movieId)
        {
            try
            {
                var sessions =
                    await _sessionService
                        .GetUpcomingSessionsByMovieIdAsync(movieId);

                var response =
                    _mapper.Map<List<MovieSessionResponse>>(sessions);

                return Ok(response);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        // POST: api/MovieSession
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateMovieSessionRequest request)
        {
            try
            {
                var session = _mapper.Map<MovieSession>(request);

                var createdSession =
                    await _sessionService.CreateSessionAsync(session);

                var response =
                    _mapper.Map<MovieSessionResponse>(createdSession);

                _logger.LogInformation(
                    "Created movie session {SessionId} for movie {MovieId}.",
                    response.Id,
                    response.MovieId);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = response.Id },
                    response);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(
                    "Movie session creation validation failed: {Error}",
                    ex.Message);

                return BadRequest(ex.Message);
            }
        }

        // PUT: api/MovieSession/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateMovieSessionRequest request)
        {
            try
            {
                var updatedSession =
                    _mapper.Map<MovieSession>(request);

                var result =
                    await _sessionService.UpdateSessionAsync(
                        id,
                        updatedSession);

                if (result == null)
                {
                    _logger.LogWarning(
                        "Movie session {SessionId} was not found for update.",
                        id);

                    return NotFound("Movie session not found.");
                }

                var response =
                    _mapper.Map<MovieSessionResponse>(result);

                _logger.LogInformation(
                    "Updated movie session {SessionId}.",
                    id);

                return Ok(response);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(
                    "Movie session update validation failed: {Error}",
                    ex.Message);

                return BadRequest(ex.Message);
            }
        }

        // DELETE: api/MovieSession/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted =
                await _sessionService.DeleteSessionAsync(id);

            if (!deleted)
            {
                _logger.LogWarning(
                    "Movie session {SessionId} was not found for deletion.",
                    id);

                return NotFound("Movie session not found.");
            }

            _logger.LogInformation(
                "Deleted movie session {SessionId}.",
                id);

            return NoContent();
        }
    }
}
