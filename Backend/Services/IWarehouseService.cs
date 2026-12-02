using StockFlow.DTOs.Common;
using StockFlow.DTOs.Warehouse;

namespace StockFlow.Services
{
    public interface IWarehouseService
    {
        Task<ApiResponseDto<List<WarehouseResponseDto>>> GetAllAsync();
        Task<ApiResponseDto<WarehouseResponseDto>> GetByIdAsync(int id);
        Task<ApiResponseDto<WarehouseResponseDto>> CreateAsync(CreateWarehouseDto dto);
        Task<ApiResponseDto<WarehouseResponseDto>> UpdateAsync(int id, UpdateWarehouseDto dto);
        Task<ApiResponseDto<bool>> DeleteAsync(int id);
    }
}
