using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockFlow.DTOs.Inventory;
using StockFlow.Services;

namespace StockFlow.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryService _inventoryService;

        public InventoryController(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        /// <summary>
        /// Gets all inventory records.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _inventoryService.GetAllAsync();
            return Ok(result);
        }

        /// <summary>
        /// Gets inventory items that are at or below their minimum stock level.
        /// </summary>
        [HttpGet("low-stock")]
        public async Task<IActionResult> GetLowStock()
        {
            var result = await _inventoryService.GetLowStockAsync();
            return Ok(result);
        }

        /// <summary>
        /// Adds stock to inventory (stock-in). Both Admin and Employee can perform this.
        /// </summary>
        [HttpPost("stock-in")]
        public async Task<IActionResult> StockIn([FromBody] StockInDto dto)
        {
            var userId = GetCurrentUserId();
            var result = await _inventoryService.StockInAsync(dto, userId);

            if (!result.Success)
            {
                if (result.Message.Contains("not found"))
                    return NotFound(result);
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Removes stock from inventory (stock-out). Both Admin and Employee can perform this.
        /// </summary>
        [HttpPost("stock-out")]
        public async Task<IActionResult> StockOut([FromBody] StockOutDto dto)
        {
            var userId = GetCurrentUserId();
            var result = await _inventoryService.StockOutAsync(dto, userId);

            if (!result.Success)
            {
                if (result.Message.Contains("not found"))
                    return NotFound(result);
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Extracts the current user's ID from the JWT claims.
        /// </summary>
        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdClaim!);
        }
    }
}
