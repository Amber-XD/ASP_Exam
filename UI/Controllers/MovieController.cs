using Serilog;
using AutoMapper;
using Bll.DTO;
using Bll.Service;
using Domain.Models;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UI.Contracts;
using System.IdentityModel.Tokens.Jwt;

namespace UI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MovieController(
        IMovieService _movieService,
        IValidator<CreateMovieRequest> _createMovieValidator,
        IValidator<UpdateMovieRequest> _updateMovieValidator,
        IMapper _mapper) : ControllerBase
    {
        private string? CurrentUserId =>
            User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

        private bool IsManagerOrAdmin =>
            User.IsInRole("Manager") || User.IsInRole("Admin");

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<List<MovieResponse>>> GetAll()
        {
            Log.Debug(
                "GetAll movies called. IsManagerOrAdmin: {IsManagerOrAdmin}",
                IsManagerOrAdmin);

            var movies = IsManagerOrAdmin
                ? await _movieService.GetAllMoviesAsync()
                : await _movieService.GetPublishedMoviesAsync();

            var response = _mapper.Map<List<MovieResponse>>(movies);

            Log.Information(
                "Retrieved {Count} movies.",
                response.Count);

            return Ok(response);
        }

        [AllowAnonymous]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<MovieResponse>> GetById(int id)
        {
            Log.Debug(
                "GetById called for MovieId: {MovieId}",
                id);

            var movie = IsManagerOrAdmin
                ? await _movieService.GetMovieByIdAsync(id)
                : await _movieService.GetPublishedMovieByIdAsync(id);

            if (movie == null)
            {
                Log.Warning(
                    "Movie with Id {MovieId} was not found.",
                    id);

                return NotFound("Movie not found.");
            }

            var response = _mapper.Map<MovieResponse>(movie);

            Log.Information(
                "Retrieved movie {MovieId} ('{MovieName}').",
                id,
                movie.Name);

            return Ok(response);
        }

        [AllowAnonymous]
        [HttpGet("search")]
        public async Task<ActionResult<List<MovieResponse>>> Search(
            [FromQuery] MovieSearchParameters parameters)
        {
            Log.Debug(
                "Movie search called with parameters: {@Parameters}",
                parameters);

            var movies =
                await _movieService.SearchPublishedMoviesAsync(parameters);

            var response = _mapper.Map<List<MovieResponse>>(movies);

            Log.Information(
                "Movie search returned {Count} results.",
                response.Count);

            return Ok(response);
        }

        [Authorize(Roles = "Manager,Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateMovieRequest request)
        {
            if (CurrentUserId == null)
            {
                Log.Warning(
                    "Unauthorized attempt to create a movie.");

                return Unauthorized();
            }

            var validation =
                await _createMovieValidator.ValidateAsync(request);

            if (!validation.IsValid)
            {
                Log.Warning(
                    "Movie creation validation failed for user {UserId}: {@Errors}",
                    CurrentUserId,
                    validation.Errors);

                return BadRequest(validation.Errors);
            }

            var movie = _mapper.Map<Movie>(request);
            movie.IsPublished = false;

            await _movieService.AddMovieAsync(movie);

            var response = _mapper.Map<MovieResponse>(movie);

            Log.Information(
                "User {UserId} created movie '{MovieName}' (Id: {MovieId}).",
                CurrentUserId,
                movie.Name,
                movie.Id);

            return StatusCode(
                StatusCodes.Status201Created,
                response);
        }

        [Authorize(Roles = "Manager,Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateAsync(
            int id,
            [FromBody] UpdateMovieRequest request)
        {
            var existingMovie =
                await _movieService.GetMovieByIdAsync(id);

            if (existingMovie == null)
            {
                Log.Warning(
                    "User {UserId} attempted to update non-existent movie {MovieId}.",
                    CurrentUserId,
                    id);

                return NotFound("Movie not found.");
            }

            var validation =
                await _updateMovieValidator.ValidateAsync(request);

            if (!validation.IsValid)
            {
                Log.Warning(
                    "Validation failed while updating movie {MovieId} by user {UserId}: {@Errors}",
                    id,
                    CurrentUserId,
                    validation.Errors);

                return BadRequest(validation.Errors);
            }

            var movie = _mapper.Map<Movie>(request);
            movie.Id = id;

            await _movieService.UpdateMovieAsync(movie);

            Log.Information(
                "User {UserId} updated movie {MovieId}.",
                CurrentUserId,
                id);

            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var movie = await _movieService.GetMovieByIdAsync(id);

            if (movie == null)
            {
                Log.Warning(
                    "Admin {UserId} attempted to delete non-existent movie {MovieId}.",
                    CurrentUserId,
                    id);

                return NotFound("Movie not found.");
            }

            try
            {
                await _movieService.DeleteMovieAsync(id);
            }
            catch (InvalidOperationException ex)
            {
                Log.Warning(
                    ex,
                    "Admin {UserId} could not delete movie {MovieId}.",
                    CurrentUserId,
                    id);

                return BadRequest(ex.Message);
            }

            Log.Information(
                "Admin {UserId} deleted movie {MovieId} ('{MovieName}').",
                CurrentUserId,
                id,
                movie.Name);

            return NoContent();
        }

        [Authorize(Policy = "PublishMoviePolicy")]
        [HttpPatch("{id:int}/publish")]
        public async Task<IActionResult> Publish(int id)
        {
            var movie = await _movieService.GetMovieByIdAsync(id);

            if (movie == null)
            {
                Log.Warning(
                    "User {UserId} attempted to publish non-existent movie {MovieId}.",
                    CurrentUserId,
                    id);

                return NotFound("Movie not found.");
            }

            await _movieService.PublishMovieAsync(id);

            var updatedMovie =
                await _movieService.GetMovieByIdAsync(id);

            Log.Information(
                "User {UserId} published movie {MovieId} ('{MovieName}').",
                CurrentUserId,
                id,
                movie.Name);

            return Ok(new
            {
                updatedMovie.Id,
                updatedMovie.Name,
                updatedMovie.IsPublished
            });
        }

        [Authorize(Policy = "PublishMoviePolicy")]
        [HttpPatch("{id:int}/unpublish")]
        public async Task<IActionResult> Unpublish(int id)
        {
            var movie = await _movieService.GetMovieByIdAsync(id);

            if (movie == null)
            {
                Log.Warning(
                    "User {UserId} attempted to unpublish non-existent movie {MovieId}.",
                    CurrentUserId,
                    id);

                return NotFound("Movie not found.");
            }

            await _movieService.UnpublishMovieAsync(id);

            Log.Information(
                "User {UserId} unpublished movie {MovieId} ('{MovieName}').",
                CurrentUserId,
                id,
                movie.Name);

            return NoContent();
        }

        [AllowAnonymous]
        [HttpGet("logs-demo")]
        public async Task<List<MovieDto>> GetMovies()
        {
            Log.Debug("GetMovies endpoint called.");

            Log.Information(
                "Fetching movies from the service.");

            Log.Warning(
                "This is a warning log for demonstration purposes.");

            Log.Error(
                "This is an error log for demonstration purposes.");

            Log.Fatal(
                "This is a critical log for demonstration purposes.");

            return await _movieService.GetAllMoviesAsync();
        }
    }
}
