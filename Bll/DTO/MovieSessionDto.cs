using System;
using System.Collections.Generic;
using System.Text;

namespace Bll.DTO
{
    public class MovieSessionDto
    {
        public int Id { get; set; }

        public int MovieId { get; set; }

        public string MovieName { get; set; } = string.Empty;


        public DateTimeOffset StartsAt { get; set; }

        public string HallName { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int AvailableSeats { get; set; }
    }

}
