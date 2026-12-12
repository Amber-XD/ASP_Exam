using Microsoft.AspNetCore.Identity;

namespace Domain.Models
{
    public class User : IdentityUser
    {
        public string DisplayName { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public string FavoriteGenre { get; set; } = string.Empty;

        public string? PhotoPath { get; set; }

        public List<Movie> OldMovie { get; set; } = new();
    }
}
