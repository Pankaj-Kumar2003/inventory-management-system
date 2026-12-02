using StockFlow.DTOs.Common;
using StockFlow.DTOs.Inventory;

namespace StockFlow.Services
{
    public interface IInventoryService
    {
        Task<ApiResponseDto<List<InventoryResponseDto>>> GetAllAsync();
        Task<ApiResponseDto<InventoryResponseDto>> StockInAsync(StockInDto dto, int userId);
        Task<ApiResponseDto<InventoryResponseDto>> StockOutAsync(StockOutDto dto, int userId);
        Task<ApiResponseDto<List<LowStockResponseDto>>> GetLowStockAsync();
    }
}
