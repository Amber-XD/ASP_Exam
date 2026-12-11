namespace UI.Contracts
{
    public class UpdateMovieSessionRequest
    {
        public int MovieId { get; set; }

        public DateTimeOffset StartsAt { get; set; }

        public string HallName { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int AvailableSeats { get; set; }
    }

}
