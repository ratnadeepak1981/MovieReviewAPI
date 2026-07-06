using Microsoft.EntityFrameworkCore;
using MovieReviewAPI.Data;
using MovieReviewAPI.Models;
using MovieReviewAPI.Repositories.Interfaces;

namespace MovieReviewAPI.Repositories.Implementations
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        // 1. Fetches a user record matching an exact email string
        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
        }

        // 2. Inserts a new user record and commits the transaction tracking context
        public async Task<User> CreateUserAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return user;
        }
        // 3. Performance optimized check to verify if an email address is taken
        public async Task<bool> UserExistsAsync(string email)
        {
            return await _context.Users
                .AnyAsync(u => u.Email.ToLower() == email.ToLower());
        }
    }
}
