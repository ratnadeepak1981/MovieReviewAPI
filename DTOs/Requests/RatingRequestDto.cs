using System.ComponentModel.DataAnnotations;

namespace MovieReviewAPI.DTOs
{
    public class RatingRequestDto
    {
        [Required(ErrorMessage = "A score rating is required.")]
        [Range(1, 5, ErrorMessage = "Score must be a whole number between 1 and 5 stars.")]
        public int Score { get; set; }
    }
}
