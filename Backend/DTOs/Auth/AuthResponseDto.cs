namespace StockFlow.DTOs.Auth
{
    /// <summary>
    /// DTO returned on successful login. Contains JWT token and user details.
    /// </summary>
    public class AuthResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}
