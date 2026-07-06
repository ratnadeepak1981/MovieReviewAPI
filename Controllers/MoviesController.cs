using Microsoft.AspNetCore.Mvc;
using MovieReviewAPI.DTOs;
using MovieReviewAPI.Services.Interfaces;

namespace MovieReviewAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // Automatically maps base route to: api/movies
    public class MoviesController : ControllerBase
    {
        private readonly IMovieService _movieService;

        public MoviesController(IMovieService movieService)
        {
            _movieService = movieService;
        }

        /// <summary>
        /// Retrieves a complete list of all movies stored inside the application database.
        /// </summary>
        [HttpGet] // Route: GET api/movies
        public async Task<ActionResult<IEnumerable<MovieResponseDto>>> GetAllMovies()
        {
            try
            {
                var movies = await _movieService.GetAllMoviesAsync();
                return Ok(movies); // Yields a 200 OK along with the JSON movie array list
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An internal server error occurred while retrieving movies." });
            }
        }

        /// <summary>
        /// Retrieves a single detailed movie record matching a specific numerical key identifier.
        /// </summary>
        [HttpGet("{movieId:int}")] // Route: GET api/movies/{movieId}
        public async Task<ActionResult<MovieResponseDto>> GetMovieById(int movieId)
        {
            try
            {
                var movie = await _movieService.GetMovieByIdAsync(movieId);

                // If the service layer returns null, intercept and throw a clean 404 response
                if (movie == null)
                {
                    return NotFound(new { message = $"Movie with ID {movieId} could not be found inside the system." });
                }

                return Ok(movie); // Yields 200 OK with the target movie structure
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = $"An internal server error occurred while pulling movie record ID {movieId}." });
            }
        }
    }
}
