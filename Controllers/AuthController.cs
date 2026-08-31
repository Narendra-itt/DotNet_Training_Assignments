using Asset_Management_System_WebAPI.Constants;
using Asset_Management_System_WebAPI.DTOs;
using Asset_Management_System_WebAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Asset_Management_System_WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // Registers a new user account using the provided signup details.
        [HttpPost("signup")]
        public async Task<IActionResult> Signup(
            [FromBody] SignupDto dto)
        {
            await _authService.SignupAsync(dto);

            return StatusCode(
                StatusCodes.Status201Created,
                new
                {
                    message = MessageConstants.AccountCreatedSuccessfully
                });
        }

        // Authenticates the user and returns the login result.
        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginDto dto)
        {
            var result = await _authService.LoginAsync(dto);

            return Ok(result);
        }

        // Signs the user out and returns a successful signout response.
        [HttpPost("signout")]
        public IActionResult Signout()
        {
            return Ok(new
            {
                message = MessageConstants.SignoutSuccessful
            });
        }
    }
}
