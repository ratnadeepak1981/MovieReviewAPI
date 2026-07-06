using MovieReviewAPI.Models;

namespace MovieReviewAPI.Repositories.Interfaces
{
    public interface IRatingRepository
    {
        Task<Rating?> GetRatingByUserAndMovieAsync(int userId, int movieId);
        Task<Rating> CreateRatingAsync(Rating rating);
        Task UpdateRatingAsync(Rating rating);
    }
}
