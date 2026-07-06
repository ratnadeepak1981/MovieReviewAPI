using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieReviewAPI.DTOs;
using MovieReviewAPI.DTOs.Responses;
using MovieReviewAPI.Services.Interfaces;

namespace MovieReviewAPI.Controllers
{

    [Authorize]
    [ApiController]
    [Route("api/movies/{movieId:int}/reviews")]
    public class ReviewsController(IReviewService reviewService) : ControllerBase
    {
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(ReviewResponseDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> CreateReview([FromRoute] int movieId,[FromBody] CreateReviewRequestDto dto,CancellationToken cancellationToken)
        {
            // Extract the authenticated User ID from JWT Identity claims safely
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized("User identifier claim is missing or malformed.");
            }

            try
            {
                var result = await reviewService.CreateReviewAsync(userId, movieId, dto, cancellationToken);

                // Returns 201 Created with the response payload
                return CreatedAtAction(nameof(CreateReview), new { movieId = result.MovieId }, result);
            }
            catch (InvalidOperationException ex)
            {
                // Handles business logic failures (e.g., user already reviewed this movie)
                return BadRequest(new { message = ex.Message });
            }
        }

        [AllowAnonymous] // Ensures anybody can view movie reviews without logging in
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<ReviewResponseDto>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetReviewsByMovieId(
        [FromRoute] int movieId,
        CancellationToken cancellationToken)
        {
            // Fetch reviews specifically matching the ID passed via the route URL path
            var reviews = await reviewService.GetReviewsByMovieIdAsync(movieId, cancellationToken);

            // Return 200 OK with the mapped list of response DTOs
            return Ok(reviews);
        }

        [HttpGet("~/api/users/me/reviews")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<ReviewResponseDto>))]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetMyReviews(CancellationToken cancellationToken)
        {
            // Safely extract the authenticated account ID from JWT claims
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized("User identifier claim is missing or malformed.");
            }

            var myReviews = await reviewService.GetMyReviewsAsync(userId, cancellationToken);

            return Ok(myReviews);
        }


        [HttpPatch("~/api/reviews/{reviewId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateReview([FromRoute] int reviewId,[FromBody] UpdateReviewRequestDto dto,CancellationToken cancellationToken)
        {
            // Extract the authenticated account ID from JWT identity claims
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized("User identifier claim is missing or malformed.");
            }

            try
            {
                var isUpdated = await reviewService.UpdateReviewAsync(reviewId, userId, dto, cancellationToken);

                if (!isUpdated)
                {
                    return NotFound(new { message = $"Review with ID {reviewId} was not found." });
                }

                return Ok(new { message = "Review updated successfully." });
            }
            catch (UnauthorizedAccessException ex)
            {
                // Triggers 403 Forbidden if a user tries to alter someone else's review record
                return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message });
            }
        }

        [HttpDelete("~/api/reviews/{reviewId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteReview([FromRoute] int reviewId, CancellationToken cancellationToken) 
        {
            // Extract the authenticated account ID from JWT identity claims
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized("User identifier claim is missing or malformed.");
            }

            try
            {
                var isDeleted = await reviewService.DeleteReviewAsync(reviewId, userId, cancellationToken);

                if (!isDeleted)
                {
                    return NotFound(new { message = $"Review with ID {reviewId} was not found." });
                }

                return Ok(new { message = "Review deleted successfully." });
            }
            catch (UnauthorizedAccessException ex)
            {
                // Triggers 403 Forbidden if a user tries to delete someone else's review record
                return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message });
            }
        }


    }
}
