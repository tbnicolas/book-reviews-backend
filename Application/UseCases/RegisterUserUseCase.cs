
using book_reviews_backend.Application.DTOs;
using book_reviews_backend.Domain.Entities;
using book_reviews_backend.Domain.Exceptions;
using book_reviews_backend.Domain.Ports;
using book_reviews_backend.Domain.Services;
using System.Threading.Tasks;

namespace book_reviews_backend.Application.UseCases
{
    public class RegisterUserUseCase
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokenService;
        private readonly PasswordValidationService _passwordValidation;

        public RegisterUserUseCase(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            ITokenService tokenService)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
            _passwordValidation = new PasswordValidationService();
        }

        public async Task<AuthSessionContract> ExecuteAsync(RegisterRequestContract request)
        {
            _passwordValidation.ValidatePassword(request.Password);

            var existingUser = await _userRepository.GetByEmailAsync(request.Email);
            if (existingUser != null)
            {
                throw new EmailAlreadyExistsException();
            }

            var passwordHash = _passwordHasher.Hash(request.Password);

            var user = User.Create(request.Username, request.Email, passwordHash);

            user = await _userRepository.CreateAsync(user);

            var token = _tokenService.GenerateToken(user);

            return new AuthSessionContract
            {
                AccessToken = token,
                User = new UserContract
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email
                }
            };
        }
    }
}
