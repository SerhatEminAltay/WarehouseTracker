using Microsoft.AspNetCore.Mvc;
using WarehouseTracker.Business.Services;
using WarehouseTracker.Entities.DTOs;

namespace WarehouseTracker.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BoxesController : ControllerBase
    {
        private readonly IBoxService _boxService;

        public BoxesController(IBoxService boxService)
        {
            _boxService = boxService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var boxes = await _boxService.GetAllBoxesAsync();
            return Ok(boxes);
        }

        [HttpPost("{boxId}/assign")]
        public async Task<IActionResult> AssignProduct(int boxId, [FromBody] AssignProductRequest request)
        {
            try
            {
                await _boxService.AssignProductToBoxAsync(boxId, request.ProductId);
                return Ok(new { message = "Ürün kutuya başarıyla atandı." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{boxId}/status")]
        public async Task<IActionResult> UpdateStatus(int boxId, [FromBody] UpdateBoxStatusRequest request)
        {
            try
            {
                await _boxService.UpdateBoxStatusAsync(boxId, request.Status);
                return Ok(new { message = "Kutu durumu güncellendi." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}