using Microsoft.EntityFrameworkCore;
using StockFlow.Data;
using StockFlow.DTOs.Common;
using StockFlow.DTOs.Product;
using StockFlow.Models;

namespace StockFlow.Services
{
    /// <summary>
    /// Handles product CRUD operations with search and pagination.
    /// </summary>
    public class ProductService : IProductService
    {
        private readonly StockFlowDbContext _context;
        private readonly ILogger<ProductService> _logger;

        public ProductService(StockFlowDbContext context, ILogger<ProductService> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Gets all products with optional search (by Name or SKU) and pagination.
        /// </summary>
        public async Task<PaginatedResponseDto<List<ProductResponseDto>>> GetAllAsync(ProductQueryDto query)
        {
            var productsQuery = _context.Products.AsQueryable();

            // Search by Name or SKU
            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var search = query.Search.ToLower();
                productsQuery = productsQuery.Where(p =>
                    p.Name.ToLower().Contains(search) ||
                    p.SKU.ToLower().Contains(search));
            }

            var totalCount = await productsQuery.CountAsync();

            var products = await productsQuery
                .OrderBy(p => p.Name)
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(p => new ProductResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    SKU = p.SKU,
                    Description = p.Description,
                    Price = p.Price,
                    MinimumStockLevel = p.MinimumStockLevel,
                    CreatedAt = p.CreatedAt,
                    UpdatedAt = p.UpdatedAt
                })
                .ToListAsync();

            return PaginatedResponseDto<List<ProductResponseDto>>.Create(
                products, totalCount, query.PageNumber, query.PageSize);
        }

        /// <summary>
        /// Gets a product by its ID.
        /// </summary>
        public async Task<ApiResponseDto<ProductResponseDto>> GetByIdAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return ApiResponseDto<ProductResponseDto>.FailResponse("Product not found.");

            var response = MapToDto(product);
            return ApiResponseDto<ProductResponseDto>.SuccessResponse(response);
        }

        /// <summary>
        /// Creates a new product. Returns 409 if SKU already exists.
        /// </summary>
        public async Task<ApiResponseDto<ProductResponseDto>> CreateAsync(CreateProductDto dto)
        {
            if (await _context.Products.AnyAsync(p => p.SKU == dto.SKU))
            {
                _logger.LogWarning("Product creation failed: SKU '{SKU}' already exists.", dto.SKU);
                return ApiResponseDto<ProductResponseDto>.FailResponse("A product with this SKU already exists.");
            }

            var product = new Product
            {
                Name = dto.Name,
                SKU = dto.SKU,
                Description = dto.Description,
                Price = dto.Price,
                MinimumStockLevel = dto.MinimumStockLevel,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Product '{Name}' (SKU: {SKU}) created.", product.Name, product.SKU);

            var response = MapToDto(product);
            return ApiResponseDto<ProductResponseDto>.SuccessResponse(response, "Product created successfully.");
        }

        /// <summary>
        /// Updates an existing product. Checks SKU uniqueness on change.
        /// </summary>
        public async Task<ApiResponseDto<ProductResponseDto>> UpdateAsync(int id, UpdateProductDto dto)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return ApiResponseDto<ProductResponseDto>.FailResponse("Product not found.");

            // Check if another product already has this SKU
            if (await _context.Products.AnyAsync(p => p.SKU == dto.SKU && p.Id != id))
            {
                _logger.LogWarning("Product update failed: SKU '{SKU}' already exists on another product.", dto.SKU);
                return ApiResponseDto<ProductResponseDto>.FailResponse("A product with this SKU already exists.");
            }

            product.Name = dto.Name;
            product.SKU = dto.SKU;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.MinimumStockLevel = dto.MinimumStockLevel;
            product.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Product '{Name}' (ID: {Id}) updated.", product.Name, product.Id);

            var response = MapToDto(product);
            return ApiResponseDto<ProductResponseDto>.SuccessResponse(response, "Product updated successfully.");
        }

        /// <summary>
        /// Deletes a product by ID.
        /// </summary>
        public async Task<ApiResponseDto<bool>> DeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return ApiResponseDto<bool>.FailResponse("Product not found.");

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Product '{Name}' (ID: {Id}) deleted.", product.Name, product.Id);

            return ApiResponseDto<bool>.SuccessResponse(true, "Product deleted successfully.");
        }

        /// <summary>
        /// Maps a Product entity to a ProductResponseDto.
        /// </summary>
        private static ProductResponseDto MapToDto(Product product)
        {
            return new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                SKU = product.SKU,
                Description = product.Description,
                Price = product.Price,
                MinimumStockLevel = product.MinimumStockLevel,
                CreatedAt = product.CreatedAt,
                UpdatedAt = product.UpdatedAt
            };
        }
    }
}
