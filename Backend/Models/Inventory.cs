namespace StockFlow.Models
{
    /// <summary>
    /// Tracks the quantity of a specific product in a specific warehouse.
    /// One record per (Product, Warehouse) combination.
    /// </summary>
    public class Inventory
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int WarehouseId { get; set; }
        public int Quantity { get; set; }
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public Product Product { get; set; } = null!;
        public Warehouse Warehouse { get; set; } = null!;
    }
}
