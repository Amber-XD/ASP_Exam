using System.ComponentModel.DataAnnotations;

namespace Bll.DTO
{
    public enum MovieSearchField
    {
        Name,
        Genre,
        Director,
        Year,
        Country,
        Keyword
    }

    public class MovieDto
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        [Range(1, 9999)]
        public int ReleaseYear { get; set; }

        [Required]
        [StringLength(50)]
        public string Genre { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Director { get; set; } = string.Empty;

        [StringLength(500)]
        public string PosterUrl { get; set; } = string.Empty;

        [StringLength(500)]
        public string MovieUrl { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Keyword { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Country { get; set; } = string.Empty;

        public bool IsPublished { get; set; }
    }
}
