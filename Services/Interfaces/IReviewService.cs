using MovieReviewAPI.DTOs;
using MovieReviewAPI.DTOs.Responses;


namespace MovieReviewAPI.Services.Interfaces;

public interface IReviewService
{
    // Added int movieId directly to the method parameters
    Task<ReviewResponseDto> CreateReviewAsync(int userId, int movieId, CreateReviewRequestDto dto, CancellationToken cancellationToken = default);
    Task<IEnumerable<ReviewResponseDto>> GetReviewsByMovieIdAsync(int movieId, CancellationToken cancellationToken = default);
    Task<IEnumerable<ReviewResponseDto>> GetMyReviewsAsync(int userId, CancellationToken cancellationToken = default);
    Task<bool> UpdateReviewAsync(int id, int userId, UpdateReviewRequestDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteReviewAsync(int id, int userId, CancellationToken cancellationToken = default);
}
