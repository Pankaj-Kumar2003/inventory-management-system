namespace StockFlow.DTOs.Warehouse
{
    /// <summary>
    /// DTO for warehouse API responses.
    /// </summary>
    public class WarehouseResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
