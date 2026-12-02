using System.ComponentModel.DataAnnotations;

namespace StockFlow.DTOs.Product
{
    /// <summary>
    /// DTO for updating an existing product.
    /// </summary>
    public class UpdateProductDto
    {
        [Required(ErrorMessage = "Product name is required.")]
        [StringLength(100, ErrorMessage = "Product name cannot exceed 100 characters.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "SKU is required.")]
        [StringLength(50, ErrorMessage = "SKU cannot exceed 50 characters.")]
        public string SKU { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Price is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0.")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Minimum stock level is required.")]
        [Range(0, int.MaxValue, ErrorMessage = "Minimum stock level cannot be negative.")]
        public int MinimumStockLevel { get; set; }
    }
}
