namespace UI.Contracts
{
    public class AccessibleMovieResponse
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Genre { get; set; } = string.Empty;

        public string PosterUrl { get; set; } = string.Empty;

        public string RequiredSubscriptionTier { get; set; } = string.Empty;

        public bool HasAccess { get; set; }
    }
    }
