using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieReviewAPI.DTOs;
using MovieReviewAPI.Services.Interfaces;

namespace MovieReviewAPI.Controllers
{
    [ApiController]
    [Route("api/movies/{movieId}/[controller]")] // Maps route to: api/movies/{movieId}/ratings
    public class RatingsController : ControllerBase
    {
        private readonly IRatingService _ratingService;

        public RatingsController(IRatingService ratingService)
        {
            _ratingService = ratingService;
        }

        /// <summary>
        /// Submits or updates a personal score rating for a specific movie.
        /// </summary>
        [HttpPost]
        [Authorize] // Enforces JWT Authentication validation rules
        public async Task<ActionResult<RatingResponseDto>> SubmitRating(int movieId, [FromBody] RatingRequestDto request)
        {
            try
            {
                // 1. EXTRACT USER ID SECURELY: Reads NameIdentifier claim from the validated JWT token
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim == null)
                {
                    return Unauthorized(new { message = "Invalid user identification claims inside token." });
                }

                int userId = int.Parse(userIdClaim.Value);

                // 2. Dispatch inputs to service engine layer
                var response = await _ratingService.SubmitRatingAsync(userId, movieId, request);

                return Ok(response);
            }
            catch (KeyNotFoundException ex)
            {
                // Returns 404 if the target movieId does not exist in the database
                return NotFound(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An internal server error occurred while processing your rating." });
            }
        }
    }
}
