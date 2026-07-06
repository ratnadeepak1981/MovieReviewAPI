using Microsoft.EntityFrameworkCore;
using MovieReviewAPI.Models;

namespace MovieReviewAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Rating> Ratings { get; set; }
        public DbSet<Review> Reviews { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ==========================================
            // RATING RELATIONSHIPS
            // ==========================================

            // One User has many Ratings | One Rating belongs to one User
            modelBuilder.Entity<Rating>()
                .HasOne(r => r.User)
                .WithMany(u => u.Ratings)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // One Movie has many Ratings | One Rating belongs to one Movie
            modelBuilder.Entity<Rating>()
                .HasOne(r => r.Movie)
                .WithMany(m => m.Ratings)
                .HasForeignKey(r => r.MovieId)
                .OnDelete(DeleteBehavior.Cascade);

            // ==========================================
            // REVIEW RELATIONSHIPS
            // ==========================================

            // One User has many Reviews | One Review belongs to one User
            modelBuilder.Entity<Review>()
                .HasOne(rv => rv.User)
                .WithMany(u => u.Reviews)
                .HasForeignKey(rv => rv.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // One Movie has many Reviews | One Review belongs to one Movie
            modelBuilder.Entity<Review>()
                .HasOne(rv => rv.Movie)
                .WithMany(m => m.Reviews)
                .HasForeignKey(rv => rv.MovieId)
                .OnDelete(DeleteBehavior.Cascade);

            // ==========================================
            // SEED DATA: SAMPLE MOVIES (ADDED)
            // ==========================================
            modelBuilder.Entity<Movie>().HasData(
                new Movie
                {
                    Id = 1,
                    Title = "Inception",
                    Description = "A thief who steals corporate secrets through the use of dream-sharing technology is given the inverse task of planting an idea into the mind of a C.E.O.",
                    ReleaseYear = 2010,
                    AverageRating = 0.00m
                },
                new Movie
                {
                    Id = 2,
                    Title = "Interstellar",
                    Description = "When Earth becomes uninhabitable, a team of explorers travels through a wormhole in space in an attempt to ensure humanity's survival.",
                    ReleaseYear = 2014,
                    AverageRating = 0.00m
                },
                new Movie
                {
                    Id = 3,
                    Title = "The Dark Knight",
                    Description = "When the menace known as the Joker wreaks havoc and chaos on the people of Gotham, Batman must accept one of the greatest psychological and physical tests of his ability to fight injustice.",
                    ReleaseYear = 2008,
                    AverageRating = 0.00m
                },
                new Movie
                {
                    Id = 4,
                    Title = "Avatar",
                    Description = "A paraplegic Marine dispatched to the moon Pandora on a unique mission becomes torn between following his orders and protecting the world he feels is his home.",
                    ReleaseYear = 2009,
                    AverageRating = 0.00m
                },
                new Movie
                {
                    Id = 5,
                    Title = "Titanic",
                    Description = "A seventeen-year-old aristocrat falls in love with a kind but poor artist aboard the luxurious, ill-fated R.M.S. Titanic.",
                    ReleaseYear = 1997,
                    AverageRating = 0.00m
                }
            );
        }
    }
}
