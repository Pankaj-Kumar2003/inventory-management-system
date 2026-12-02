using System.ComponentModel.DataAnnotations;

namespace StockFlow.DTOs.Warehouse
{
    /// <summary>
    /// DTO for updating an existing warehouse.
    /// </summary>
    public class UpdateWarehouseDto
    {
        [Required(ErrorMessage = "Warehouse name is required.")]
        [StringLength(100, ErrorMessage = "Warehouse name cannot exceed 100 characters.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Location is required.")]
        [StringLength(200, ErrorMessage = "Location cannot exceed 200 characters.")]
        public string Location { get; set; } = string.Empty;
    }
}
