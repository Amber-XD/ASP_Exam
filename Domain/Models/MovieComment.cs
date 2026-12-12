using System.ComponentModel.DataAnnotations;

namespace Domain.Models
{
    public class MovieComment
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue)]
        public int MovieId { get; set; }

        [Required]
        [StringLength(100)]
        public string AuthorName { get; set; } = string.Empty;

        [Required]
        [StringLength(2000)]
        public string Text { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public Movie Movie { get; set; } = null!;
    }
}
