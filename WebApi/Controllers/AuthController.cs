using book_reviews_backend.Application.DTOs;
using book_reviews_backend.Application.UseCases;
using book_reviews_backend.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace book_reviews_backend.WebApi.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly RegisterUserUseCase _registerUseCase;
        private readonly LoginUserUseCase _loginUseCase;

        public AuthController(
            RegisterUserUseCase registerUseCase,
            LoginUserUseCase loginUseCase)
        {
            _registerUseCase = registerUseCase;
            _loginUseCase = loginUseCase;
        }

        [HttpPost("register")]
        public async Task<ActionResult<AuthSessionContract>> Register([FromBody] RegisterRequestContract request)
        {
            try
            {
                var result = await _registerUseCase.ExecuteAsync(request);
                return Ok(result);
            }
            catch (EmailAlreadyExistsException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (DomainException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred during registration" });
            }
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthSessionContract>> Login([FromBody] LoginRequestContract request)
        {
            try
            {
                var result = await _loginUseCase.ExecuteAsync(request);
                return Ok(result);
            }
            catch (InvalidCredentialsException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred during login" });
            }
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            return Ok();
        }
    }
}
