using book_reviews_backend.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace book_reviews_backend.Domain.Services
{
    public class PasswordValidationService
    {
        public void ValidatePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < 4)
            {
                throw new WeakPasswordException();
            }

        }
    }
}
