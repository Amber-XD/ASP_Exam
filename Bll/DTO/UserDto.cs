using System;
using System.Collections.Generic;
using System.Text;


namespace Bll.DTO
{
    public class UserDto
    {
        public string Login { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public string ConfirmPassword { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public string FavoriteGenre { get; set; } = string.Empty;

        public string? Phone { get; set; }

        public string? PhotoPath { get; set; }

        public int Age { get; set; }
    }
}
