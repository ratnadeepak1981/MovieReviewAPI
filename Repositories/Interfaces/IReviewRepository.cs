using MovieReviewAPI.Models;

namespace MovieReviewAPI.Repositories.Interfaces;

public interface IReviewRepository
{
    Task<IEnumerable<Review>> GetReviewsByMovieIdAsync(int movieId, CancellationToken cancellationToken = default);
    Task<Review?> GetReviewByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Review>> GetReviewsByUserIdAsync(int userId, CancellationToken cancellationToken = default);
    Task<Review> CreateReviewAsync(Review review, CancellationToken cancellationToken = default);
    Task<bool> UpdateReviewAsync(Review review, CancellationToken cancellationToken = default);
    Task<bool> DeleteReviewAsync(int id, CancellationToken cancellationToken = default);
    Task<Review?> GetReviewByUserAndMovieAsync(int userId, int movieId, CancellationToken cancellationToken = default);
}
