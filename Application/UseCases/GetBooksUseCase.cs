using book_reviews_backend.Domain.Entities;
using book_reviews_backend.Domain.Ports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace book_reviews_backend.Application.UseCases
{
    public class GetBooksUseCase
    {
        private readonly IBookRepository _bookRepository;

        public GetBooksUseCase(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public async Task<List<Book>> ExecuteAsync(string? search, string? category)
        {
            return await _bookRepository.GetAllAsync(search, category);
        }
    }
}
