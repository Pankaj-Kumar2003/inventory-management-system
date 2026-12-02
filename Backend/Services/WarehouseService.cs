using Microsoft.EntityFrameworkCore;
using StockFlow.Data;
using StockFlow.DTOs.Common;
using StockFlow.DTOs.Warehouse;
using StockFlow.Models;

namespace StockFlow.Services
{
    /// <summary>
    /// Handles warehouse CRUD operations.
    /// </summary>
    public class WarehouseService : IWarehouseService
    {
        private readonly StockFlowDbContext _context;
        private readonly ILogger<WarehouseService> _logger;

        public WarehouseService(StockFlowDbContext context, ILogger<WarehouseService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ApiResponseDto<List<WarehouseResponseDto>>> GetAllAsync()
        {
            var warehouses = await _context.Warehouses
                .OrderBy(w => w.Name)
                .Select(w => new WarehouseResponseDto
                {
                    Id = w.Id,
                    Name = w.Name,
                    Location = w.Location,
                    CreatedAt = w.CreatedAt
                })
                .ToListAsync();

            return ApiResponseDto<List<WarehouseResponseDto>>.SuccessResponse(warehouses);
        }

        public async Task<ApiResponseDto<WarehouseResponseDto>> GetByIdAsync(int id)
        {
            var warehouse = await _context.Warehouses.FindAsync(id);

            if (warehouse == null)
                return ApiResponseDto<WarehouseResponseDto>.FailResponse("Warehouse not found.");

            var response = MapToDto(warehouse);
            return ApiResponseDto<WarehouseResponseDto>.SuccessResponse(response);
        }

        public async Task<ApiResponseDto<WarehouseResponseDto>> CreateAsync(CreateWarehouseDto dto)
        {
            var warehouse = new Warehouse
            {
                Name = dto.Name,
                Location = dto.Location,
                CreatedAt = DateTime.UtcNow
            };

            _context.Warehouses.Add(warehouse);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Warehouse '{Name}' created at '{Location}'.", warehouse.Name, warehouse.Location);

            var response = MapToDto(warehouse);
            return ApiResponseDto<WarehouseResponseDto>.SuccessResponse(response, "Warehouse created successfully.");
        }

        public async Task<ApiResponseDto<WarehouseResponseDto>> UpdateAsync(int id, UpdateWarehouseDto dto)
        {
            var warehouse = await _context.Warehouses.FindAsync(id);

            if (warehouse == null)
                return ApiResponseDto<WarehouseResponseDto>.FailResponse("Warehouse not found.");

            warehouse.Name = dto.Name;
            warehouse.Location = dto.Location;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Warehouse '{Name}' (ID: {Id}) updated.", warehouse.Name, warehouse.Id);

            var response = MapToDto(warehouse);
            return ApiResponseDto<WarehouseResponseDto>.SuccessResponse(response, "Warehouse updated successfully.");
        }

        public async Task<ApiResponseDto<bool>> DeleteAsync(int id)
        {
            var warehouse = await _context.Warehouses.FindAsync(id);

            if (warehouse == null)
                return ApiResponseDto<bool>.FailResponse("Warehouse not found.");

            _context.Warehouses.Remove(warehouse);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Warehouse '{Name}' (ID: {Id}) deleted.", warehouse.Name, warehouse.Id);

            return ApiResponseDto<bool>.SuccessResponse(true, "Warehouse deleted successfully.");
        }

        private static WarehouseResponseDto MapToDto(Warehouse warehouse)
        {
            return new WarehouseResponseDto
            {
                Id = warehouse.Id,
                Name = warehouse.Name,
                Location = warehouse.Location,
                CreatedAt = warehouse.CreatedAt
            };
        }
    }
}
