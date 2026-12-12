using System.ComponentModel.DataAnnotations;

namespace Bll.DTO
{
    public class MovieCommentDto
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue)]
        public int MovieId { get; set; }

        [Required]
        [StringLength(100)]
        public string AuthorName { get; set; } = string.Empty;

        [Required]
        [StringLength(2000, MinimumLength = 1)]
        public string Text { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}
