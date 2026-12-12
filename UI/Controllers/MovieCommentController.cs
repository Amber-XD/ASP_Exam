using AutoMapper;
using Bll.Service;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UI.Contracts;

namespace UI.Controllers
{
    [Route("api/movies/{movieId}/comments")]
    [ApiController]
    public class MovieCommentController(
        IMovieCommentService _commentService,
        IValidator<CreateMovieCommentRequest> _createValidator,
        IValidator<UpdateMovieCommentRequest> _updateValidator,
        IMapper _mapper) : ControllerBase
    {
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetComments([FromRoute] int movieId)
        {
            try
            {
                var comments = await _commentService.GetCommentsByMovieIdAsync(movieId);

                return Ok(comments);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateComment(
            [FromRoute] int movieId,
            [FromBody] CreateMovieCommentRequest request)
        {
            var validationResult = await _createValidator.ValidateAsync(request);

            if (!validationResult.IsValid)
                return BadRequest(validationResult.Errors);

            var comment = _mapper.Map<Domain.Models.MovieComment>(request);
            comment.MovieId = movieId;

            try
            {
                await _commentService.AddCommentAsync(comment);

                var response = _mapper.Map<MovieCommentResponse>(comment);

                return CreatedAtAction(
                    nameof(GetComments),
                    new { movieId },
                    response);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateComment(
            [FromRoute] int movieId,
            [FromRoute] int id,
            [FromBody] UpdateMovieCommentRequest request)
        {
            var validationResult = await _updateValidator.ValidateAsync(request);

            if (!validationResult.IsValid)
                return BadRequest(validationResult.Errors);

            var comment = _mapper.Map<Domain.Models.MovieComment>(request);
            comment.Id = id;

            try
            {
                await _commentService.UpdateCommentAsync(comment, movieId);

                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteComment(
            [FromRoute] int movieId,
            [FromRoute] int id)
        {
            try
            {
                await _commentService.DeleteCommentAsync(id, movieId);

                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}
