
using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Domain.Models
{
    public class Movie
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

        public ICollection<MovieComment> Comments { get; set; } = new List<MovieComment>();

        public ICollection<MovieSession> Sessions { get; set; } = new List<MovieSession>();

        public bool IsPublished { get; set; } = false;

        public SubscriptionTier RequiredSubscriptionTier { get; set; }
            = SubscriptionTier.Free;
    }
}
