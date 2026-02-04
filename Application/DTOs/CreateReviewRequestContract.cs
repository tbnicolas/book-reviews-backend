using System;
using System.ComponentModel.DataAnnotations;

namespace book_reviews_backend.Application.DTOs
{
    public class CreateReviewRequestContract
    {
        [Required]
        [Range(1, 5)]
        public int Rating { get; set; }

        [Required]
        [StringLength(500, MinimumLength = 4)]
        public string Comment { get; set; } = string.Empty;
    }
}
