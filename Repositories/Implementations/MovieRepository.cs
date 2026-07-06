using Microsoft.EntityFrameworkCore;
using MovieReviewAPI.Data;
using MovieReviewAPI.Models;
using MovieReviewAPI.Repositories.Interfaces;

namespace MovieReviewAPI.Repositories.Implementations
{
    public class MovieRepository : IMovieRepository
    {
        private readonly AppDbContext _context;

        public MovieRepository(AppDbContext context)
        {
            _context = context;
        }

        // 1. Fetches all movies along with their tracked evaluation details
        public async Task<IEnumerable<Movie>> GetAllMoviesAsync()
        {
            return await _context.Movies
                .AsNoTracking() // Performance Optimization: Disables runtime entity modification tracking
                .ToListAsync();
        }

        // 2. Fetches an isolated movie profile matching an exact numerical key index
        public async Task<Movie?> GetMovieByIdAsync(int id)
        {
            return await _context.Movies
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);
        }
    }
}
