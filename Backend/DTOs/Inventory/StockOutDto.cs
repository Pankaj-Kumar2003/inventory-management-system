using System.ComponentModel.DataAnnotations;

namespace StockFlow.DTOs.Inventory
{
    /// <summary>
    /// DTO for removing stock from inventory (stock-out operation).
    /// </summary>
    public class StockOutDto
    {
        [Required(ErrorMessage = "Product ID is required.")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Warehouse ID is required.")]
        public int WarehouseId { get; set; }

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; }
    }
}
