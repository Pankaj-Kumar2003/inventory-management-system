namespace StockFlow.Models
{
    /// <summary>
    /// Represents a warehouse / storage location.
    /// </summary>
    public class Warehouse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();
        public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
    }
}
