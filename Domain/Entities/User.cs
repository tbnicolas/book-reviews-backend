using book_reviews_backend.Domain.Exceptions;
using System;

namespace book_reviews_backend.Domain.Entities
{
    public class User
    {
        public string Id { get; private set; } = Guid.NewGuid().ToString();
        public string Username { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string PasswordHash { get; private set; } = string.Empty;
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

        private User() { }

        public static User Create(string username, string email, string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(username) || username.Length < 2 || username.Length > 30)
            {
                throw new InvalidUsernameException();
            }

            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
            {
                throw new DomainException("Invalid email format");
            }

            if (string.IsNullOrWhiteSpace(passwordHash))
            {
                throw new DomainException("Password hash is required");
            }

            var user = new User
            {
                Id = Guid.NewGuid().ToString(),
                Username = username.Trim(),
                Email = email.Trim().ToLowerInvariant(),
                PasswordHash = passwordHash,
                CreatedAt = DateTime.UtcNow
            };

            return user;
        }
    }
}
