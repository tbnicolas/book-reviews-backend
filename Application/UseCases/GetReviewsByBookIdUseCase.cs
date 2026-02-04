using book_reviews_backend.Domain.Entities;
using book_reviews_backend.Domain.Ports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace book_reviews_backend.Application.UseCases
{
    public class GetReviewsByBookIdUseCase
    {
        private readonly IReviewRepository _reviewRepository;

        public GetReviewsByBookIdUseCase(IReviewRepository reviewRepository)
        {
            _reviewRepository = reviewRepository;
        }

        public async Task<List<Review>> ExecuteAsync(string bookId)
        {
            return await _reviewRepository.GetByBookIdAsync(bookId);
        }
    }
}
