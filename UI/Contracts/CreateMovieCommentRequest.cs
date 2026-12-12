using System.ComponentModel.DataAnnotations;

namespace UI.Contracts
{
    public class CreateMovieCommentRequest
    {
        [Required]
        [StringLength(100)]
        public string AuthorName { get; set; } = string.Empty;

        [Required]
        [StringLength(2000, MinimumLength = 1)]
        public string Text { get; set; } = string.Empty;
    }
}
