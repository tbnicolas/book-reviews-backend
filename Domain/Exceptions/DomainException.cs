using System;

namespace book_reviews_backend.Domain.Exceptions
{
    public class DomainException : Exception
    {
        public DomainException(string message) : base(message)
        {
        }
    }

    public class EmailAlreadyExistsException : DomainException
    {
        public EmailAlreadyExistsException() : base("Email already registered")
        {
        }
    }

    public class InvalidCredentialsException : DomainException
    {
        public InvalidCredentialsException() : base("Invalid credentials")
        {
        }
    }

    public class WeakPasswordException : DomainException
    {
        public WeakPasswordException() : base("Password must be at least 4 characters")
        {
        }
    }

    public class InvalidUsernameException : DomainException
    {
        public InvalidUsernameException() : base("Username must be between 2 and 30 characters")
        {
        }
    }

    public class InvalidRatingException : DomainException
    {
        public InvalidRatingException() : base("Rating must be between 1 and 5")
        {
        }
    }

    public class InvalidCommentException : DomainException
    {
        public InvalidCommentException() : base("Comment must be between 4 and 500 characters")
        {
        }
    }
}
