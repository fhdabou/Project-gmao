using Microsoft.AspNetCore.Mvc;
using ProjectGmao.Models;
using ProjectGmao.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProjectGmao.Controllers
{
    /// <summary>
    /// Assets controller for managing industrial assets
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AssetsController : ControllerBase
    {
        private readonly IAssetService _assetService;

        public AssetsController(IAssetService assetService)
        {
            _assetService = assetService;
        }

        /// <summary>
        /// Create a new asset
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<Asset>> CreateAsset([FromBody] Asset asset)
        {
            try
            {
                var createdAsset = await _assetService.CreateAssetAsync(asset);
                return CreatedAtAction(nameof(GetAsset), new { id = createdAsset.Id }, createdAsset);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get asset by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<Asset>> GetAsset(int id)
        {
            var asset = await _assetService.GetAssetByIdAsync(id);
            if (asset == null)
                return NotFound();
            return Ok(asset);
        }

        /// <summary>
        /// Get all assets
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Asset>>> GetAllAssets()
        {
            var assets = await _assetService.GetAllAssetsAsync();
            return Ok(assets);
        }

        /// <summary>
        /// Get assets by department
        /// </summary>
        [HttpGet("department/{departmentId}")]
        public async Task<ActionResult<IEnumerable<Asset>>> GetAssetsByDepartment(int departmentId)
        {
            var assets = await _assetService.GetAssetsByDepartmentAsync(departmentId);
            return Ok(assets);
        }

        /// <summary>
        /// Get assets by status
        /// </summary>
        [HttpGet("status/{status}")]
        public async Task<ActionResult<IEnumerable<Asset>>> GetAssetsByStatus(string status)
        {
            var assets = await _assetService.GetAssetsByStatusAsync(status);
            return Ok(assets);
        }

        /// <summary>
        /// Update asset
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<Asset>> UpdateAsset(int id, [FromBody] Asset asset)
        {
            if (id != asset.Id)
                return BadRequest();

            try
            {
                var updatedAsset = await _assetService.UpdateAssetAsync(asset);
                return Ok(updatedAsset);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Update asset status
        /// </summary>
        [HttpPatch("{id}/status")]
        public async Task<ActionResult<bool>> UpdateAssetStatus(int id, [FromBody] UpdateStatusRequest request)
        {
            try
            {
                var result = await _assetService.UpdateAssetStatusAsync(id, request.Status);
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
        /// Delete asset
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> DeleteAsset(int id)
        {
            try
            {
                var result = await _assetService.DeleteAssetAsync(id);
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
        /// Get assets with overdue maintenance
        /// </summary>
        [HttpGet("overdue-maintenance")]
        public async Task<ActionResult<IEnumerable<Asset>>> GetOverdueMaintenanceAssets()
        {
            var assets = await _assetService.GetOverdueMaintenanceAssetsAsync();
            return Ok(assets);
        }
    }

    public class UpdateStatusRequest
    {
        public string Status { get; set; }
    }
}
