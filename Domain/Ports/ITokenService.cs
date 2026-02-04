using book_reviews_backend.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace book_reviews_backend.Domain.Ports
{
    public interface ITokenService
    {
        string GenerateToken(User user);
    }
}
