using System.ComponentModel.DataAnnotations;

namespace UI.Contracts
{
    public class CreateMovieRequest
    {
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

        [Required]
        [StringLength(100)]
        public string Keyword { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Country { get; set; } = string.Empty;

        [StringLength(500)]
        public string? PosterUrl { get; set; }

        [StringLength(500)]
        public string? MovieUrl { get; set; }
    }
}
