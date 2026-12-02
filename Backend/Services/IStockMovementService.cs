using StockFlow.DTOs.Common;
using StockFlow.DTOs.StockMovement;

namespace StockFlow.Services
{
    public interface IStockMovementService
    {
        Task<ApiResponseDto<List<StockMovementResponseDto>>> GetAllAsync();
    }
}
