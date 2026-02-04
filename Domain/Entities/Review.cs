using book_reviews_backend.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace book_reviews_backend.Domain.Entities
{
    public class Review
    {
        public string Id { get; private set; } = Guid.NewGuid().ToString();
        public string BookId { get; private set; } = string.Empty;
        public string UserId { get; private set; } = string.Empty;
        public string Username { get; private set; } = string.Empty;
        public int Rating { get; private set; }
        public string Comment { get; private set; } = string.Empty;
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

        public Book? Book { get; set; }
        public User? User { get; set; }

        private Review() { }

        public static Review Create(string bookId, string userId, string username, int rating, string comment)
        {
            if (rating < 1 || rating > 5)
            {
                throw new InvalidRatingException();
            }

            if (string.IsNullOrWhiteSpace(comment) || comment.Length < 4 || comment.Length > 500)
            {
                throw new InvalidCommentException();
            }

            if (string.IsNullOrWhiteSpace(bookId))
            {
                throw new DomainException("Book ID is required");
            }

            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new DomainException("User ID is required");
            }

            var review = new Review
            {
                Id = Guid.NewGuid().ToString(),
                BookId = bookId,
                UserId = userId,
                Username = username,
                Rating = rating,
                Comment = comment.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            return review;
        }
    }
}
