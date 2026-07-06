using Microsoft.AspNetCore.Mvc;
using MovieReviewAPI.DTOs;
using MovieReviewAPI.Services.Interfaces;

namespace MovieReviewAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // Automatically maps to: api/auth
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// Registers a new user account into the application database.
        /// </summary>
        [HttpPost("register")] // Route: POST api/auth/register
        public async Task<ActionResult<AuthResponseDto>> Register([FromBody] RegisterRequestDto request)
        {
            try
            {
                // DTO validations run automatically before hitting this block
                var response = await _authService.RegisterAsync(request);
                return Ok(response);
            }
            catch (ApplicationException ex)
            {
                // Returns a clean 400 Bad Request error if the email is already in use
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception)
            {
                // Fallback catch-all for any unhandled infrastructure issues
                return StatusCode(500, new { message = "An error occurred during registration." });
            }
        }

        /// <summary>
        /// Validates login credentials and yields user data along with an access token.
        /// </summary>
        [HttpPost("login")] // Route: POST api/auth/login
        public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginRequestDto request)
        {
            try
            {
                var response = await _authService.LoginAsync(request);
                return Ok(response);
            }
            catch (ApplicationException ex)
            {
                // Returns a clean 401 Unauthorized for bad emails or invalid passwords
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred during login." });
            }
        }
    }
}
