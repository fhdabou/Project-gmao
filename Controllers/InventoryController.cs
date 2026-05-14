using Microsoft.AspNetCore.Mvc;
using ProjectGmao.Models;
using ProjectGmao.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProjectGmao.Controllers
{
    /// <summary>
    /// Inventory controller for managing spare parts and inventory
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryService _inventoryService;

        public InventoryController(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        /// <summary>
        /// Create a new part
        /// </summary>
        [HttpPost("parts")]
        public async Task<ActionResult<Part>> CreatePart([FromBody] Part part)
        {
            try
            {
                var createdPart = await _inventoryService.CreatePartAsync(part);
                return CreatedAtAction(nameof(GetPart), new { id = createdPart.Id }, createdPart);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get part by ID
        /// </summary>
        [HttpGet("parts/{id}")]
        public async Task<ActionResult<Part>> GetPart(int id)
        {
            var part = await _inventoryService.GetPartByIdAsync(id);
            if (part == null)
                return NotFound();
            return Ok(part);
        }

        /// <summary>
        /// Get all parts
        /// </summary>
        [HttpGet("parts")]
        public async Task<ActionResult<IEnumerable<Part>>> GetAllParts()
        {
            var parts = await _inventoryService.GetAllPartsAsync();
            return Ok(parts);
        }

        /// <summary>
        /// Get low stock parts
        /// </summary>
        [HttpGet("parts/low-stock")]
        public async Task<ActionResult<IEnumerable<Part>>> GetLowStockParts()
        {
            var parts = await _inventoryService.GetLowStockPartsAsync();
            return Ok(parts);
        }

        /// <summary>
        /// Get parts by category
        /// </summary>
        [HttpGet("parts/category/{category}")]
        public async Task<ActionResult<IEnumerable<Part>>> GetPartsByCategory(string category)
        {
            var parts = await _inventoryService.GetPartsByCategoryAsync(category);
            return Ok(parts);
        }

        /// <summary>
        /// Update part
        /// </summary>
        [HttpPut("parts/{id}")]
        public async Task<ActionResult<Part>> UpdatePart(int id, [FromBody] Part part)
        {
            if (id != part.Id)
                return BadRequest();

            try
            {
                var updatedPart = await _inventoryService.UpdatePartAsync(part);
                return Ok(updatedPart);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Update part stock
        /// </summary>
        [HttpPost("parts/{id}/stock")]
        public async Task<ActionResult<bool>> UpdatePartStock(int id, [FromBody] UpdateStockDto dto)
        {
            try
            {
                var result = await _inventoryService.UpdatePartStockAsync(id, dto.Quantity, dto.MovementType, dto.Reference);
                if (!result)
                    return NotFound();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get inventory history for a part
        /// </summary>
        [HttpGet("parts/{id}/history")]
        public async Task<ActionResult<IEnumerable<PartInventory>>> GetPartInventoryHistory(int id)
        {
            var history = await _inventoryService.GetPartInventoryHistoryAsync(id);
            return Ok(history);
        }
    }

    public class UpdateStockDto
    {
        public int Quantity { get; set; }
        public string MovementType { get; set; } // In, Out, Adjustment, Return
        public string Reference { get; set; }
    }
}
