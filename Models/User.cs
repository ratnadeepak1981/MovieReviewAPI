using System.ComponentModel.DataAnnotations;
namespace MovieReviewAPI.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // One User has Many Ratings
        public ICollection<Rating> Ratings { get; set; } = new List<Rating>();

        // One User has Many Reviews
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
