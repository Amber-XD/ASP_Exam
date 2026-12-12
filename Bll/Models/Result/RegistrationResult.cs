using System;
using System.Collections.Generic;
using System.Text;
using Bll.DTO;

namespace Bll.Models.Result
{
    public class RegistrationResult
    {
        public bool Success { get; set; }

        public string? UserId { get; set; }

        public UserProfileDto? Profile { get; set; }

        public string[] Errors { get; set; } = Array.Empty<string>();
    }

}
