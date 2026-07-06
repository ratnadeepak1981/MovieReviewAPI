using MovieReviewAPI.DTOs;
using MovieReviewAPI.Models;
using MovieReviewAPI.Repositories.Interfaces;
using MovieReviewAPI.Services.Interfaces;

namespace MovieReviewAPI.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _tokenService; // 1. Inject the TokenService

        public AuthService(IUserRepository userRepository, ITokenService tokenService)
        {
            _userRepository = userRepository;
            _tokenService = tokenService; // 2. Assign to field
        }

        // 1. REGISTRATION METHOD
        public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request)
        {
            if (await _userRepository.UserExistsAsync(request.Email))
            {
                throw new ApplicationException($"The email address '{request.Email}' is already in use.");
            }

            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.Password);

            var newUser = new User
            {
                FullName = request.FullName,
                Email = request.Email,
                PasswordHash = hashedPassword,
                CreatedAt = DateTime.UtcNow
            };

            var createdUser = await _userRepository.CreateUserAsync(newUser);

            // 3. Generate a real token using the new user entity record
            string token = _tokenService.GenerateToken(createdUser);

            return new AuthResponseDto
            {
                UserId = createdUser.Id,
                FullName = createdUser.FullName,
                Email = createdUser.Email,
                Token = token // 4. Return the real token
            };
        }

        // 2. LOGIN METHOD
        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
        {
            var user = await _userRepository.GetUserByEmailAsync(request.Email);

            if (user == null)
            {
                throw new ApplicationException("Invalid email address or password configuration.");
            }

            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
            if (!isPasswordValid)
            {
                throw new ApplicationException("Invalid email address or password configuration.");
            }

            // 5. Generate a real token using the authenticated user record
            string token = _tokenService.GenerateToken(user);

            return new AuthResponseDto
            {
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Token = token // 6. Return the real token
            };
        }
    }
}
