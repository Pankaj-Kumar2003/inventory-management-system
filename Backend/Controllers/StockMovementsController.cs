using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockFlow.Services;

namespace StockFlow.Controllers
{
    [ApiController]
    [Route("api/stock-movements")]
    [Authorize]
    public class StockMovementsController : ControllerBase
    {
        private readonly IStockMovementService _stockMovementService;

        public StockMovementsController(IStockMovementService stockMovementService)
        {
            _stockMovementService = stockMovementService;
        }

        /// <summary>
        /// Gets all stock movement history, ordered by most recent first.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _stockMovementService.GetAllAsync();
            return Ok(result);
        }
    }
}
