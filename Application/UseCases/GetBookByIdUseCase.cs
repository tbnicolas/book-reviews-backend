using book_reviews_backend.Domain.Entities;
using book_reviews_backend.Domain.Ports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace book_reviews_backend.Application.UseCases
{
    public class GetBookByIdUseCase
    {
        private readonly IBookRepository _bookRepository;

        public GetBookByIdUseCase(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public async Task<Book> ExecuteAsync(string id)
        {
            return await _bookRepository.GetByIdAsync(id);
        }
    }
}
