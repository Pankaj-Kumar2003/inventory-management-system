using StockFlow.DTOs.Common;
using StockFlow.DTOs.Product;

namespace StockFlow.Services
{
    public interface IProductService
    {
        Task<PaginatedResponseDto<List<ProductResponseDto>>> GetAllAsync(ProductQueryDto query);
        Task<ApiResponseDto<ProductResponseDto>> GetByIdAsync(int id);
        Task<ApiResponseDto<ProductResponseDto>> CreateAsync(CreateProductDto dto);
        Task<ApiResponseDto<ProductResponseDto>> UpdateAsync(int id, UpdateProductDto dto);
        Task<ApiResponseDto<bool>> DeleteAsync(int id);
    }
}
