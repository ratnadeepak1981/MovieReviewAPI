using Microsoft.EntityFrameworkCore;
using MovieReviewAPI.Models;
using MovieReviewAPI.Repositories.Interfaces;
using MovieReviewAPI.Data;

namespace MovieReviewAPI.Repositories.Implementations;

public class ReviewRepository(AppDbContext context) : IReviewRepository
{
    public async Task<IEnumerable<Review>> GetReviewsByMovieIdAsync(int movieId, CancellationToken cancellationToken = default)
    {
        return await context.Reviews
            .Include(r => r.Movie) // Loads the [dbo].[Movies] table data
            .Include(r => r.User)  // Loads the [dbo].[Users] table data
            .Where(r => r.MovieId == movieId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Review?> GetReviewByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await context.Reviews
            .Include(r => r.Movie)
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Review>> GetReviewsByUserIdAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await context.Reviews
            .Include(r => r.Movie)
            .Include(r => r.User)
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Review> CreateReviewAsync(Review review, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(review);

        context.Reviews.Add(review);
        await context.SaveChangesAsync(cancellationToken);

        // Reload relationships for the created response DTO mapping
        await context.Entry(review).Reference(r => r.Movie).LoadAsync(cancellationToken);
        await context.Entry(review).Reference(r => r.User).LoadAsync(cancellationToken);

        return review;
    }

    public async Task<bool> UpdateReviewAsync(Review review, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(review);

        context.Entry(review).State = EntityState.Modified;

        try
        {
            await context.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await ReviewExistsAsync(review.Id, cancellationToken))
            {
                return false;
            }
            throw;
        }
    }

    public async Task<bool> DeleteReviewAsync(int id, CancellationToken cancellationToken = default)
    {
        var review = await context.Reviews.FindAsync(id, cancellationToken);
        if (review == null)
        {
            return false;
        }

        context.Reviews.Remove(review);
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<Review?> GetReviewByUserAndMovieAsync(int userId, int movieId, CancellationToken cancellationToken = default)
    {
        return await context.Reviews
            .Include(r => r.Movie)
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.UserId == userId && r.MovieId == movieId, cancellationToken);
    }

    private async Task<bool> ReviewExistsAsync(int id, CancellationToken cancellationToken)
    {
        return await context.Reviews.AnyAsync(e => e.Id == id, cancellationToken);
    }
}
