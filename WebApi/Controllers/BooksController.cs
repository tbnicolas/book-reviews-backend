using book_reviews_backend.Application.DTOs;
using book_reviews_backend.Application.UseCases;
using book_reviews_backend.Domain.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace book_reviews_backend.WebApi.Controllers
{
    [ApiController]
    [Route("api/books")]
    public class BooksController : ControllerBase
    {
        private readonly GetBooksUseCase _getBooksUseCase;
        private readonly GetBookByIdUseCase _getBookByIdUseCase;
        private readonly GetReviewsByBookIdUseCase _getReviewsUseCase;
        private readonly CreateReviewUseCase _createReviewUseCase;

        public BooksController(
            GetBooksUseCase getBooksUseCase,
            GetBookByIdUseCase getBookByIdUseCase,
            GetReviewsByBookIdUseCase getReviewsUseCase,
            CreateReviewUseCase createReviewUseCase)
        {
            _getBooksUseCase = getBooksUseCase;
            _getBookByIdUseCase = getBookByIdUseCase;
            _getReviewsUseCase = getReviewsUseCase;
            _createReviewUseCase = createReviewUseCase;
        }

        [HttpGet]
        public async Task<ActionResult<List<BookContract>>> GetBooks([FromQuery] string? q , [FromQuery] string? category )
        {
            try
            {
                var books = await _getBooksUseCase.ExecuteAsync(q, category);

                var bookContracts = books.Select(b => new BookContract
                {
                    Id = b.Id,
                    Title = b.Title,
                    Author = b.Author,
                    Category = b.Category,
                    Summary = b.Summary,
                    CoverUrl = b.CoverUrl
                }).ToList();

                return Ok(bookContracts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while fetching books" });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BookContract>> GetBookById(string id)
        {
            try
            {
                var book = await _getBookByIdUseCase.ExecuteAsync(id);
                if (book == null)
                {
                    return NotFound(new { message = "Book not found" });
                }

                var bookContract = new BookContract
                {
                    Id = book.Id,
                    Title = book.Title,
                    Author = book.Author,
                    Category = book.Category,
                    Summary = book.Summary,
                    CoverUrl = book.CoverUrl
                };

                return Ok(bookContract);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while fetching the book" });
            }
        }

        [HttpGet("{bookId}/reviews")]
        public async Task<ActionResult<List<ReviewContract>>> GetReviews(string bookId)
        {
            try
            {
                var reviews = await _getReviewsUseCase.ExecuteAsync(bookId);

                var reviewContracts = reviews.Select(r => new ReviewContract
                {
                    Id = r.Id,
                    BookId = r.BookId,
                    Username = r.Username,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt.ToString("o")
                }).ToList();

                return Ok(reviewContracts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while fetching reviews" });
            }
        }

        [Authorize]
        [HttpPost("{bookId}/reviews")]
        public async Task<ActionResult<ReviewContract>> CreateReview(string bookId, [FromBody] CreateReviewRequestContract request)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { message = "User not authenticated" });
                }

                var review = await _createReviewUseCase.ExecuteAsync(bookId, userId, request);


                var reviewContract = new ReviewContract
                {
                    Id = review.Id,
                    BookId = review.BookId,
                    Username = review.Username,
                    Rating = review.Rating,
                    Comment = review.Comment,
                    CreatedAt = review.CreatedAt.ToString("o")
                };

                return CreatedAtAction(nameof(GetReviews), new { bookId }, reviewContract);
            }
            catch (DomainException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while creating the review" });
            }
        }
    }
}
