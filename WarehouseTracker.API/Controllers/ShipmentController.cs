using Microsoft.AspNetCore.Mvc;
using WarehouseTracker.Business.Services;

namespace WarehouseTracker.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShipmentController : ControllerBase
    {
        private readonly IBoxService _boxService;

        public ShipmentController(IBoxService boxService)
        {
            _boxService = boxService;
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary()
        {
            var summary = await _boxService.GetShipmentSummaryAsync();
            return Ok(summary);
        }
    }
}