using book_reviews_backend.Application.DTOs;
using book_reviews_backend.Domain.Entities;
using book_reviews_backend.Domain.Exceptions;
using book_reviews_backend.Domain.Ports;
using System.Threading.Tasks;

namespace book_reviews_backend.Application.UseCases
{
    public class CreateReviewUseCase
    {
        private readonly IReviewRepository _reviewRepository;
        private readonly IBookRepository _bookRepository;
        private readonly IUserRepository _userRepository;

        public CreateReviewUseCase(
            IReviewRepository reviewRepository,
            IBookRepository bookRepository,
            IUserRepository userRepository)
        {
            _reviewRepository = reviewRepository;
            _bookRepository = bookRepository;
            _userRepository = userRepository;
        }

        public async Task<Review> ExecuteAsync(string bookId, string userId, CreateReviewRequestContract request)
        {
            var book = await _bookRepository.GetByIdAsync(bookId);
            if (book == null)
            {
                throw new DomainException("Book not found");
            }

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                throw new DomainException("User not found");
            }

            var review = Review.Create(bookId, userId, user.Username, request.Rating, request.Comment);

            return await _reviewRepository.CreateAsync(review);
        }
    }
}
