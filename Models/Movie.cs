using Microsoft.AspNetCore.Mvc.ViewEngines;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MovieReviewAPI.Models
{
    public class Movie
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public int ReleaseYear { get; set; }

        // Configures SQL Server to store decimals precisely (e.g., 4.5 out of 5.0)
        [Column(TypeName = "decimal(3,2)")]
        public decimal AverageRating { get; set; } = 0.00m;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Property: Link to establish a One-to-Many relationship (One Movie has Many Rating and Reviews)
       

        // One Movie has Many Ratings
        public ICollection<Rating> Ratings { get; set; } = new List<Rating>();

        // One Movie has Many Reviews
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
