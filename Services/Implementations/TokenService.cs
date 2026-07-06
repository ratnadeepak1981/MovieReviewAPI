using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using MovieReviewAPI.Models;
using MovieReviewAPI.Services.Interfaces;

namespace MovieReviewAPI.Services.Implementations
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _config;
        private readonly SymmetricSecurityKey _key;

        public TokenService(IConfiguration config)
        {
            _config = config;

            // Extracts the secret key from appsettings.json and converts it to a byte array
            var secretKey = _config["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key is missing from configuration.");
            _key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        }

        public string GenerateToken(User user)
        {
            // 1. Define user Identity Claims (Properties baked securely inside the token)
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.GivenName, user.FullName)
            };

            // 2. Select the signing algorithm (HMAC SHA256)
            var creds = new SigningCredentials(_key, SecurityAlgorithms.HmacSha256Signature);

            // 3. Extract metadata configurations from appsettings.json
            var issuer = _config["Jwt:Issuer"];
            var audience = _config["Jwt:Audience"];
            var expireMinutes = double.Parse(_config["Jwt:ExpireMinutes"] ?? "60");

            // 4. Construct the descriptive token configuration schema
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(expireMinutes),
                SigningCredentials = creds,
                Issuer = issuer,
                Audience = audience
            };

            // 5. Instantiate the handler to generate and serialize the raw string token
            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
    }
}
