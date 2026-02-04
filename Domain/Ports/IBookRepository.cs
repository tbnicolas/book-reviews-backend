using book_reviews_backend.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace book_reviews_backend.Domain.Ports
{
    public interface IBookRepository
    {
        Task<List<Book>> GetAllAsync(string? search, string? category);
        Task<Book?> GetByIdAsync(string id);
        Task<Book> CreateAsync(Book book);
    }
}
