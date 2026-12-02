using System.ComponentModel.DataAnnotations;

namespace StockFlow.DTOs.User
{
    /// <summary>
    /// DTO for Admin to create a new user. Role must be "Admin" or "Employee".
    /// </summary>
    public class CreateUserDto
    {
        [Required(ErrorMessage = "Username is required.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 50 characters.")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "A valid email address is required.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Role is required.")]
        [RegularExpression("^(Admin|Employee)$", ErrorMessage = "Role must be 'Admin' or 'Employee'.")]
        public string Role { get; set; } = string.Empty;
    }
}
