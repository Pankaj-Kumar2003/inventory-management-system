using Microsoft.EntityFrameworkCore;
using StockFlow.Data;
using StockFlow.DTOs.Common;
using StockFlow.DTOs.User;
using StockFlow.Models;

namespace StockFlow.Services
{
    /// <summary>
    /// Handles user management. Admin-only operations.
    /// </summary>
    public class UserService : IUserService
    {
        private readonly StockFlowDbContext _context;
        private readonly ILogger<UserService> _logger;

        public UserService(StockFlowDbContext context, ILogger<UserService> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Creates a new user. Returns user info without JWT — only login generates tokens.
        /// </summary>
        public async Task<ApiResponseDto<UserResponseDto>> CreateUserAsync(CreateUserDto dto)
        {
            // Check for duplicate username
            if (await _context.Users.AnyAsync(u => u.Username == dto.Username))
            {
                _logger.LogWarning("User creation failed: Username '{Username}' already exists.", dto.Username);
                return ApiResponseDto<UserResponseDto>.FailResponse("Username already exists.");
            }

            // Check for duplicate email
            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
            {
                _logger.LogWarning("User creation failed: Email '{Email}' already exists.", dto.Email);
                return ApiResponseDto<UserResponseDto>.FailResponse("Email already exists.");
            }

            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = dto.Role,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            _logger.LogInformation("User '{Username}' created with role '{Role}'.", user.Username, user.Role);

            var response = new UserResponseDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                Role = user.Role,
                CreatedAt = user.CreatedAt
            };

            return ApiResponseDto<UserResponseDto>.SuccessResponse(response, "User created successfully.");
        }
    }
}
