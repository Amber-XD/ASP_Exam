using System.ComponentModel.DataAnnotations;

namespace Bll.DTO
{
    public class MovieSessionDto
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue)]
        public int MovieId { get; set; }

        [Required]
        [StringLength(100)]
        public string MovieName { get; set; } = string.Empty;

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
