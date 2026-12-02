namespace StockFlow.Models
{
    /// <summary>
    /// Records every stock-in and stock-out operation for audit purposes.
    /// </summary>
    public class StockMovement
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int WarehouseId { get; set; }
        public int UserId { get; set; }
        public MovementType MovementType { get; set; }
        public int Quantity { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public Product Product { get; set; } = null!;
        public Warehouse Warehouse { get; set; } = null!;
        public User User { get; set; } = null!;
    }
}
