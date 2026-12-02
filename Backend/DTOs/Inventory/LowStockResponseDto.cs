namespace StockFlow.DTOs.Inventory
{
    /// <summary>
    /// DTO for low-stock detection responses.
    /// </summary>
    public class LowStockResponseDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public int WarehouseId { get; set; }
        public string WarehouseName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public int MinimumStockLevel { get; set; }
    }
}
