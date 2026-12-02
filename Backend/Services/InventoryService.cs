using Microsoft.EntityFrameworkCore;
using StockFlow.Data;
using StockFlow.DTOs.Common;
using StockFlow.DTOs.Inventory;
using StockFlow.Models;

namespace StockFlow.Services
{
    /// <summary>
    /// Handles inventory operations: stock-in, stock-out, and low-stock detection.
    /// </summary>
    public class InventoryService : IInventoryService
    {
        private readonly StockFlowDbContext _context;
        private readonly ILogger<InventoryService> _logger;

        public InventoryService(StockFlowDbContext context, ILogger<InventoryService> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Gets all inventory records with product and warehouse names.
        /// </summary>
        public async Task<ApiResponseDto<List<InventoryResponseDto>>> GetAllAsync()
        {
            var inventory = await _context.Inventory
                .Include(i => i.Product)
                .Include(i => i.Warehouse)
                .OrderBy(i => i.Product.Name)
                .Select(i => new InventoryResponseDto
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    ProductName = i.Product.Name,
                    ProductSKU = i.Product.SKU,
                    WarehouseId = i.WarehouseId,
                    WarehouseName = i.Warehouse.Name,
                    Quantity = i.Quantity,
                    LastUpdated = i.LastUpdated
                })
                .ToListAsync();

            return ApiResponseDto<List<InventoryResponseDto>>.SuccessResponse(inventory);
        }

        /// <summary>
        /// Adds stock to inventory. Creates inventory record if it doesn't exist.
        /// Inventory update and StockMovement creation are saved together in a single SaveChangesAsync call.
        /// </summary>
        public async Task<ApiResponseDto<InventoryResponseDto>> StockInAsync(StockInDto dto, int userId)
        {
            // Validate product exists
            var product = await _context.Products.FindAsync(dto.ProductId);
            if (product == null)
                return ApiResponseDto<InventoryResponseDto>.FailResponse("Product not found.");

            // Validate warehouse exists
            var warehouse = await _context.Warehouses.FindAsync(dto.WarehouseId);
            if (warehouse == null)
                return ApiResponseDto<InventoryResponseDto>.FailResponse("Warehouse not found.");

            // Find or create inventory record
            var inventory = await _context.Inventory
                .FirstOrDefaultAsync(i => i.ProductId == dto.ProductId && i.WarehouseId == dto.WarehouseId);

            if (inventory == null)
            {
                inventory = new Inventory
                {
                    ProductId = dto.ProductId,
                    WarehouseId = dto.WarehouseId,
                    Quantity = dto.Quantity,
                    LastUpdated = DateTime.UtcNow
                };
                _context.Inventory.Add(inventory);
            }
            else
            {
                inventory.Quantity += dto.Quantity;
                inventory.LastUpdated = DateTime.UtcNow;
            }

            // Create stock movement record
            var movement = new StockMovement
            {
                ProductId = dto.ProductId,
                WarehouseId = dto.WarehouseId,
                UserId = userId,
                MovementType = MovementType.StockIn,
                Quantity = dto.Quantity,
                CreatedAt = DateTime.UtcNow
            };
            _context.StockMovements.Add(movement);

            // Save both inventory update and movement together
            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Stock-in: {Quantity} units of '{Product}' added to '{Warehouse}' by user {UserId}.",
                dto.Quantity, product.Name, warehouse.Name, userId);

            var response = new InventoryResponseDto
            {
                Id = inventory.Id,
                ProductId = inventory.ProductId,
                ProductName = product.Name,
                ProductSKU = product.SKU,
                WarehouseId = inventory.WarehouseId,
                WarehouseName = warehouse.Name,
                Quantity = inventory.Quantity,
                LastUpdated = inventory.LastUpdated
            };

            return ApiResponseDto<InventoryResponseDto>.SuccessResponse(response, "Stock added successfully.");
        }

        /// <summary>
        /// Removes stock from inventory. Validates sufficient stock exists before removal.
        /// Inventory update and StockMovement creation are saved together in a single SaveChangesAsync call.
        /// </summary>
        public async Task<ApiResponseDto<InventoryResponseDto>> StockOutAsync(StockOutDto dto, int userId)
        {
            // Validate product exists
            var product = await _context.Products.FindAsync(dto.ProductId);
            if (product == null)
                return ApiResponseDto<InventoryResponseDto>.FailResponse("Product not found.");

            // Validate warehouse exists
            var warehouse = await _context.Warehouses.FindAsync(dto.WarehouseId);
            if (warehouse == null)
                return ApiResponseDto<InventoryResponseDto>.FailResponse("Warehouse not found.");

            // Find inventory record
            var inventory = await _context.Inventory
                .FirstOrDefaultAsync(i => i.ProductId == dto.ProductId && i.WarehouseId == dto.WarehouseId);

            if (inventory == null)
                return ApiResponseDto<InventoryResponseDto>.FailResponse(
                    "No inventory record found for this product in this warehouse.");

            // Validate sufficient stock
            if (dto.Quantity > inventory.Quantity)
            {
                _logger.LogWarning(
                    "Stock-out rejected: Requested {Requested} but only {Available} available for '{Product}' in '{Warehouse}'.",
                    dto.Quantity, inventory.Quantity, product.Name, warehouse.Name);
                return ApiResponseDto<InventoryResponseDto>.FailResponse(
                    $"Insufficient stock. Available: {inventory.Quantity}, Requested: {dto.Quantity}.");
            }

            // Update inventory
            inventory.Quantity -= dto.Quantity;
            inventory.LastUpdated = DateTime.UtcNow;

            // Create stock movement record
            var movement = new StockMovement
            {
                ProductId = dto.ProductId,
                WarehouseId = dto.WarehouseId,
                UserId = userId,
                MovementType = MovementType.StockOut,
                Quantity = dto.Quantity,
                CreatedAt = DateTime.UtcNow
            };
            _context.StockMovements.Add(movement);

            // Save both inventory update and movement together
            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Stock-out: {Quantity} units of '{Product}' removed from '{Warehouse}' by user {UserId}.",
                dto.Quantity, product.Name, warehouse.Name, userId);

            var response = new InventoryResponseDto
            {
                Id = inventory.Id,
                ProductId = inventory.ProductId,
                ProductName = product.Name,
                ProductSKU = product.SKU,
                WarehouseId = inventory.WarehouseId,
                WarehouseName = warehouse.Name,
                Quantity = inventory.Quantity,
                LastUpdated = inventory.LastUpdated
            };

            return ApiResponseDto<InventoryResponseDto>.SuccessResponse(response, "Stock removed successfully.");
        }

        /// <summary>
        /// Returns inventory records where quantity is at or below the product's minimum stock level.
        /// Simple LINQ query — no background jobs or notifications.
        /// </summary>
        public async Task<ApiResponseDto<List<LowStockResponseDto>>> GetLowStockAsync()
        {
            var lowStock = await _context.Inventory
                .Include(i => i.Product)
                .Include(i => i.Warehouse)
                .Where(i => i.Quantity <= i.Product.MinimumStockLevel)
                .OrderBy(i => i.Quantity)
                .Select(i => new LowStockResponseDto
                {
                    ProductId = i.ProductId,
                    ProductName = i.Product.Name,
                    SKU = i.Product.SKU,
                    WarehouseId = i.WarehouseId,
                    WarehouseName = i.Warehouse.Name,
                    Quantity = i.Quantity,
                    MinimumStockLevel = i.Product.MinimumStockLevel
                })
                .ToListAsync();

            return ApiResponseDto<List<LowStockResponseDto>>.SuccessResponse(lowStock);
        }
    }
}
