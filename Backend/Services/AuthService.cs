using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StockFlow.Data;
using StockFlow.DTOs.Auth;
using StockFlow.DTOs.Common;
using StockFlow.Models;

namespace StockFlow.Services
{
    /// <summary>
    /// Handles user authentication: login and JWT token generation.
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly StockFlowDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthService> _logger;

        public AuthService(StockFlowDbContext context, IConfiguration configuration, ILogger<AuthService> logger)
        {
            _context = context;
            _configuration = configuration;
            _logger = logger;
        }

        /// <summary>
        /// Authenticates a user and returns a JWT token on success.
        /// </summary>
        public async Task<ApiResponseDto<AuthResponseDto>> LoginAsync(LoginDto loginDto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == loginDto.Username);

            if (user == null)
            {
                _logger.LogWarning("Login failed: User '{Username}' not found.", loginDto.Username);
                return ApiResponseDto<AuthResponseDto>.FailResponse("Invalid username or password.");
            }

            if (!BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
            {
                _logger.LogWarning("Login failed: Invalid password for user '{Username}'.", loginDto.Username);
                return ApiResponseDto<AuthResponseDto>.FailResponse("Invalid username or password.");
            }

            var token = GenerateJwtToken(user);

            _logger.LogInformation("User '{Username}' logged in successfully.", user.Username);

            var response = new AuthResponseDto
            {
                Token = token,
                Username = user.Username,
                Email = user.Email,
                Role = user.Role
            };

            return ApiResponseDto<AuthResponseDto>.SuccessResponse(response, "Login successful.");
        }

        /// <summary>
        /// Generates a JWT token containing UserId, Username, and Role claims.
        /// </summary>
        private string GenerateJwtToken(User user)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(double.Parse(jwtSettings["ExpiryInMinutes"]!)),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
