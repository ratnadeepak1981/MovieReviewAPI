using MovieReviewAPI.DTOs;

namespace MovieReviewAPI.Services.Interfaces
{
    public interface IRatingService
    {
        Task<RatingResponseDto> SubmitRatingAsync(int userId, int movieId, RatingRequestDto request);
    }
}
