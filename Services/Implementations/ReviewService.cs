using MovieReviewAPI.DTOs;
using MovieReviewAPI.DTOs.Responses;
using MovieReviewAPI.Models;
using MovieReviewAPI.Repositories.Interfaces;
using MovieReviewAPI.Services.Interfaces;

namespace MovieReviewAPI.Services.Implementations;

public class ReviewService(IReviewRepository reviewRepository) : IReviewService
{
    // Updated signature to accept movieId independently from the route context
    public async Task<ReviewResponseDto> CreateReviewAsync(int userId, int movieId, CreateReviewRequestDto dto, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        // Enforce business rule: Prevent multiple entries for the same movie by a single user
        var existingReview = await reviewRepository.GetReviewByUserAndMovieAsync(userId, movieId, cancellationToken);
        if (existingReview != null)
        {
            throw new InvalidOperationException("You have already reviewed this movie.");
        }

        var review = new Review
        {
            UserId = userId,
            MovieId = movieId, // Map from the explicit method parameter now
            Title = dto.Title,
            Content = dto.Content,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var createdReview = await reviewRepository.CreateReviewAsync(review, cancellationToken);

        return MapToResponseDto(createdReview);
    }

    public async Task<IEnumerable<ReviewResponseDto>> GetReviewsByMovieIdAsync(int movieId, CancellationToken cancellationToken = default)
    {
        var reviews = await reviewRepository.GetReviewsByMovieIdAsync(movieId, cancellationToken);
        return reviews.Select(MapToResponseDto);
    }

    public async Task<IEnumerable<ReviewResponseDto>> GetMyReviewsAsync(int userId, CancellationToken cancellationToken = default)
    {
        var reviews = await reviewRepository.GetReviewsByUserIdAsync(userId, cancellationToken);
        return reviews.Select(MapToResponseDto);
    }

    public async Task<bool> UpdateReviewAsync(int id, int userId, UpdateReviewRequestDto dto, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var review = await reviewRepository.GetReviewByIdAsync(id, cancellationToken);
        if (review == null) return false;

        if (review.UserId != userId)
        {
            throw new UnauthorizedAccessException("You are not authorized to update this review.");
        }

        review.Title = dto.Title;
        review.Content = dto.Content;
        review.UpdatedAt = DateTime.UtcNow;

        return await reviewRepository.UpdateReviewAsync(review, cancellationToken);
    }

    public async Task<bool> DeleteReviewAsync(int id, int userId, CancellationToken cancellationToken = default)
    {
        var review = await reviewRepository.GetReviewByIdAsync(id, cancellationToken);
        if (review == null) return false;

        if (review.UserId != userId)
        {
            throw new UnauthorizedAccessException("You are not authorized to delete this review.");
        }

        return await reviewRepository.DeleteReviewAsync(id, cancellationToken);
    }

    private static ReviewResponseDto MapToResponseDto(Review review)
    {
        return new ReviewResponseDto
        {
            Id = review.Id,
            MovieId = review.MovieId,
            MovieTitle = review.Movie?.Title ?? "Unknown Movie",
            UserName = review.User?.FullName ?? "Anonymous",
            Title = review.Title,
            Content = review.Content,
            CreatedAt = review.CreatedAt,
            UpdatedAt = review.UpdatedAt
        };
    }
}
