using Microsoft.EntityFrameworkCore;
using StockFlow.Data;
using StockFlow.DTOs.Common;
using StockFlow.DTOs.StockMovement;

namespace StockFlow.Services
{
    /// <summary>
    /// Handles retrieval of stock movement history.
    /// </summary>
    public class StockMovementService : IStockMovementService
    {
        private readonly StockFlowDbContext _context;

        public StockMovementService(StockFlowDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Gets all stock movements, ordered by most recent first.
        /// Includes product, warehouse, and user names.
        /// </summary>
        public async Task<ApiResponseDto<List<StockMovementResponseDto>>> GetAllAsync()
        {
            var movements = await _context.StockMovements
                .Include(sm => sm.Product)
                .Include(sm => sm.Warehouse)
                .Include(sm => sm.User)
                .OrderByDescending(sm => sm.CreatedAt)
                .Select(sm => new StockMovementResponseDto
                {
                    Id = sm.Id,
                    ProductId = sm.ProductId,
                    ProductName = sm.Product.Name,
                    WarehouseId = sm.WarehouseId,
                    WarehouseName = sm.Warehouse.Name,
                    UserId = sm.UserId,
                    Username = sm.User.Username,
                    MovementType = sm.MovementType.ToString(),
                    Quantity = sm.Quantity,
                    CreatedAt = sm.CreatedAt
                })
                .ToListAsync();

            return ApiResponseDto<List<StockMovementResponseDto>>.SuccessResponse(movements);
        }
    }
}
