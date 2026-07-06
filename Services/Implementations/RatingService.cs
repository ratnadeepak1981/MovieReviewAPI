using Microsoft.EntityFrameworkCore;
using MovieReviewAPI.Data; // Required to fetch the Movie entity to update its average
using MovieReviewAPI.DTOs;
using MovieReviewAPI.Models;
using MovieReviewAPI.Repositories.Interfaces;
using MovieReviewAPI.Services.Interfaces;

namespace MovieReviewAPI.Services.Implementations
{
    public class RatingService : IRatingService
    {
        private readonly IRatingRepository _ratingRepository;
        private readonly AppDbContext _context; // Injected to calculate averages over the table sets

        public RatingService(IRatingRepository ratingRepository, AppDbContext context)
        {
            _ratingRepository = ratingRepository;
            _context = context;
        }

        public async Task<RatingResponseDto> SubmitRatingAsync(int userId, int movieId, RatingRequestDto request)
        {
            // 1. Verify that the target movie actually exists in the database
            var movie = await _context.Movies.FindAsync(movieId);
            if (movie == null)
            {
                throw new KeyNotFoundException($"Movie with ID {movieId} does not exist.");
            }

            // 2. Check if this specific user has already rated this movie before
            var existingRating = await _ratingRepository.GetRatingByUserAndMovieAsync(userId, movieId);
            int finalScore = request.Score;

            if (existingRating != null)
            {
                // UPDATE FLOW: Overwrite the previous score value
                existingRating.Score = request.Score;
                existingRating.UpdatedAt = DateTime.UtcNow;
                await _ratingRepository.UpdateRatingAsync(existingRating);
            }
            else
            {
                // INSERT FLOW: Create a new database rating record
                var newRating = new Rating
                {
                    UserId = userId,
                    MovieId = movieId,
                    Score = request.Score,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                await _ratingRepository.CreateRatingAsync(newRating);
            }

            // 3. CORE BUSINESS LOGIC: Recalculate the overall Average Rating for this specific movie
            var ratingsList = await _context.Ratings
                .Where(r => r.MovieId == movieId)
                .Select(r => r.Score)
                .ToListAsync();

            decimal newAverage = ratingsList.Count > 0 ? (decimal)ratingsList.Average() : 0.00m;

            // Update the movie entity tracking record with the new precise average value
            movie.AverageRating = Math.Round(newAverage, 2);
            await _context.SaveChangesAsync();

            // 4. Return the synchronized mapped response DTO payload
            return new RatingResponseDto
            {
                MovieId = movieId,
                UserId = userId,
                Score = finalScore,
                AverageRating = movie.AverageRating
            };
        }
    }
}
