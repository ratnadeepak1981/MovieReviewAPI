using MovieReviewAPI.DTOs;
using MovieReviewAPI.Repositories.Interfaces;
using MovieReviewAPI.Services.Interfaces;

namespace MovieReviewAPI.Services.Implementations
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _movieRepository;

        public MovieService(IMovieRepository movieRepository)
        {
            _movieRepository = movieRepository;
        }

        // 1. Fetches all records from the repository and maps them to a safe collection of DTOs
        public async Task<IEnumerable<MovieResponseDto>> GetAllMoviesAsync()
        {
            var movies = await _movieRepository.GetAllMoviesAsync();

            // Transform raw database entity records into exposed schema formats
            return movies.Select(movie => new MovieResponseDto
            {
                Id = movie.Id,
                Title = movie.Title,
                Description = movie.Description,
                ReleaseYear = movie.ReleaseYear,
                AverageRating = movie.AverageRating
            });
        }

        // 2. Fetches a single record and returns mapped data, or null if it cannot be found
        public async Task<MovieResponseDto?> GetMovieByIdAsync(int id)
        {
            var movie = await _movieRepository.GetMovieByIdAsync(id);

            if (movie == null)
            {
                return null; // Return null so the calling controller can issue a clean 404 response
            }

            return new MovieResponseDto
            {
                Id = movie.Id,
                Title = movie.Title,
                Description = movie.Description,
                ReleaseYear = movie.ReleaseYear,
                AverageRating = movie.AverageRating
            };
        }
    }
}
