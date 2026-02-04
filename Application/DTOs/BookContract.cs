using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace book_reviews_backend.Application.DTOs
{
    public class BookContract
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public string CoverUrl { get; set; } = string.Empty;
    }
}
