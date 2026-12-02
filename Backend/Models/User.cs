namespace StockFlow.Models
{
    /// <summary>
    /// Represents a user in the StockFlow system.
    /// </summary>
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty; // "Admin" or "Employee"
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
    }
}
