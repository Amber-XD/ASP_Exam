using System.ComponentModel.DataAnnotations;

namespace Domain.Models
{
    public class MovieSession
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue)]
        public int MovieId { get; set; }

        public Movie Movie { get; set; } = null!;

        public DateTimeOffset StartsAt { get; set; }

        [Required]
        [StringLength(100)]
        public string HallName { get; set; } = string.Empty;

        [Range(typeof(decimal), "0", "999999")]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue)]
        public int AvailableSeats { get; set; }
    }
}
