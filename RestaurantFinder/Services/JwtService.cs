using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using RestaurantFinder.Models;

namespace RestaurantFinder.Services
{
    public interface IJwtService
    {
        string GenerateToken(ApplicationUser user); // Changed from User to ApplicationUser
        string? ValidateToken(string token); // Changed return type to string since Identity uses string IDs
    }

    public class JwtService : IJwtService
    {
        private readonly IConfiguration _configuration;
        private readonly string _secretKey;

        public JwtService(IConfiguration configuration)
        {
            _configuration = configuration;
            _secretKey = _configuration["Jwt:SecretKey"] ?? throw new ArgumentNullException("Jwt:SecretKey");
        }

        public string GenerateToken(ApplicationUser user) // Changed parameter type
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_secretKey);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id ?? string.Empty), // Ensure non-null
                    new Claim(ClaimTypes.Email, user.Email ?? string.Empty), // Ensure non-null
                    new Claim(ClaimTypes.GivenName, user.FirstName ?? string.Empty), // Ensure non-null
                    new Claim(ClaimTypes.Surname, user.LastName ?? string.Empty), // Ensure non-null
                    new Claim(ClaimTypes.Role, user.Role ?? string.Empty), // Ensure non-null
                    new Claim("FullName", user.FullName ?? string.Empty) // Ensure non-null
                }),
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
                Issuer = _configuration["Jwt:Issuer"],
                Audience = _configuration["Jwt:Audience"]
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        public string? ValidateToken(string token) // Changed return type to string
        {
            if (string.IsNullOrEmpty(token))
                return null;

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_secretKey);

            try
            {
                tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidIssuer = _configuration["Jwt:Issuer"],
                    ValidAudience = _configuration["Jwt:Audience"],
                    ClockSkew = TimeSpan.Zero
                }, out SecurityToken validatedToken);

                var jwtToken = (JwtSecurityToken)validatedToken;
                var userId = jwtToken.Claims.First(x => x.Type == ClaimTypes.NameIdentifier).Value; // No parsing needed

                return userId;
            }
            catch
            {
                return null;
            }
        }
    }
}   