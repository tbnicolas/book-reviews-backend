using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace book_reviews_backend.Application.DTOs
{
    public class AuthSessionContract
    {
        public string AccessToken { get; set; } = string.Empty;
        public UserContract User { get; set; } = new();
    }

    public class UserContract
    {
        public string Id { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
