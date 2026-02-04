using book_reviews_backend.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace book_reviews_backend.Domain.Ports
{
    public interface IReviewRepository
    {
        Task<List<Review>> GetByBookIdAsync(string bookId);
        Task<Review> CreateAsync(Review review);
    }
}
