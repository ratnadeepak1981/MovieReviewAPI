using Microsoft.EntityFrameworkCore;
using MovieReviewAPI.Data;
using MovieReviewAPI.Models;
using MovieReviewAPI.Repositories.Interfaces;

namespace MovieReviewAPI.Repositories.Implementations
{
    public class RatingRepository : IRatingRepository
    {
        private readonly AppDbContext _context;

        public RatingRepository(AppDbContext context)
        {
            _context = context;
        }

        // 1. Checks if a user has already rated a specific movie
        public async Task<Rating?> GetRatingByUserAndMovieAsync(int userId, int movieId)
        {
            return await _context.Ratings
                .FirstOrDefaultAsync(r => r.UserId == userId && r.MovieId == movieId);
        }

        // 2. Inserts a brand new score entry into the database
        public async Task<Rating> CreateRatingAsync(Rating rating)
        {
            await _context.Ratings.AddAsync(rating);
            await _context.SaveChangesAsync();
            return rating;
        }

        // 3. Updates an existing rating score record
        public async Task UpdateRatingAsync(Rating rating)
        {
            _context.Ratings.Update(rating);
            await _context.SaveChangesAsync();
        }
    }
}
