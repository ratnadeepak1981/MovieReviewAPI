using System.ComponentModel.DataAnnotations;

namespace MovieReviewAPI.DTOs
{
    public class CreateReviewRequestDto
    {
        [Required(ErrorMessage = "A review title is required.")]
        [MinLength(3, ErrorMessage = "Title must be at least 3 characters long.")]
        [MaxLength(150, ErrorMessage = "Title cannot exceed 150 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Review content body text is required.")]
        [MinLength(10, ErrorMessage = "Review content must be at least 10 characters long to provide useful feedback.")]
        [MaxLength(2000, ErrorMessage = "Review content cannot exceed 2000 characters.")]
        public string Content { get; set; } = string.Empty;
    }
}
