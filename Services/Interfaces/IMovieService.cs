using MovieReviewAPI.DTOs;

namespace MovieReviewAPI.Services.Interfaces
{
    public interface IMovieService
    {
        Task<IEnumerable<MovieResponseDto>> GetAllMoviesAsync();
        Task<MovieResponseDto?> GetMovieByIdAsync(int id);
    }
}
