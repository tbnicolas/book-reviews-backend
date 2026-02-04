using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace book_reviews_backend.Domain.Ports
{
    public interface IPasswordHasher
    {
        string Hash(string password);
        bool Verify(string password, string hash);
    }
}
