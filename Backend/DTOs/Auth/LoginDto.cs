using System.ComponentModel.DataAnnotations;

namespace StockFlow.DTOs.Auth
{
    /// <summary>
    /// DTO for user login requests.
    /// </summary>
    public class LoginDto
    {
        [Required(ErrorMessage = "Username is required.")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        public string Password { get; set; } = string.Empty;
    }
}
