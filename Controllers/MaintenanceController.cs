using Microsoft.AspNetCore.Mvc;
using ProjectGmao.Models;
using ProjectGmao.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProjectGmao.Controllers
{
    /// <summary>
    /// Maintenance controller for managing maintenance requests and schedules
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class MaintenanceController : ControllerBase
    {
        private readonly IMaintenanceService _maintenanceService;

        public MaintenanceController(IMaintenanceService maintenanceService)
        {
            _maintenanceService = maintenanceService;
        }

        /// <summary>
        /// Create a new maintenance request
        /// </summary>
        [HttpPost("requests")]
        public async Task<ActionResult<MaintenanceRequest>> CreateRequest([FromBody] MaintenanceRequest request)
        {
            try
            {
                var createdRequest = await _maintenanceService.CreateMaintenanceRequestAsync(request);
                return CreatedAtAction(nameof(GetRequest), new { id = createdRequest.Id }, createdRequest);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get maintenance request by ID
        /// </summary>
        [HttpGet("requests/{id}")]
        public async Task<ActionResult<MaintenanceRequest>> GetRequest(int id)
        {
            var request = await _maintenanceService.GetMaintenanceRequestByIdAsync(id);
            if (request == null)
                return NotFound();
            return Ok(request);
        }

        /// <summary>
        /// Get all maintenance requests
        /// </summary>
        [HttpGet("requests")]
        public async Task<ActionResult<IEnumerable<MaintenanceRequest>>> GetAllRequests()
        {
            var requests = await _maintenanceService.GetAllMaintenanceRequestsAsync();
            return Ok(requests);
        }

        /// <summary>
        /// Get requests by asset
        /// </summary>
        [HttpGet("requests/asset/{assetId}")]
        public async Task<ActionResult<IEnumerable<MaintenanceRequest>>> GetRequestsByAsset(int assetId)
        {
            var requests = await _maintenanceService.GetRequestsByAssetAsync(assetId);
            return Ok(requests);
        }

        /// <summary>
        /// Get requests by status
        /// </summary>
        [HttpGet("requests/status/{status}")]
        public async Task<ActionResult<IEnumerable<MaintenanceRequest>>> GetRequestsByStatus(string status)
        {
            var requests = await _maintenanceService.GetRequestsByStatusAsync(status);
            return Ok(requests);
        }

        /// <summary>
        /// Get requests assigned to user
        /// </summary>
        [HttpGet("requests/assignee/{userId}")]
        public async Task<ActionResult<IEnumerable<MaintenanceRequest>>> GetRequestsByAssignee(int userId)
        {
            var requests = await _maintenanceService.GetRequestsByAssigneeAsync(userId);
            return Ok(requests);
        }

        /// <summary>
        /// Update maintenance request
        /// </summary>
        [HttpPut("requests/{id}")]
        public async Task<ActionResult<MaintenanceRequest>> UpdateRequest(int id, [FromBody] MaintenanceRequest request)
        {
            if (id != request.Id)
                return BadRequest();

            try
            {
                var updatedRequest = await _maintenanceService.UpdateMaintenanceRequestAsync(request);
                return Ok(updatedRequest);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Complete maintenance request
        /// </summary>
        [HttpPost("requests/{id}/complete")]
        public async Task<ActionResult<bool>> CompleteRequest(int id, [FromBody] CompleteRequestDto dto)
        {
            try
            {
                var result = await _maintenanceService.CompleteMaintenanceRequestAsync(id, dto.CompletionNotes);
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
        /// Assign maintenance request to technician
        /// </summary>
        [HttpPost("requests/{id}/assign")]
        public async Task<ActionResult<bool>> AssignRequest(int id, [FromBody] AssignRequestDto dto)
        {
            try
            {
                var result = await _maintenanceService.AssignMaintenanceRequestAsync(id, dto.UserId);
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
        /// Get overdue maintenance requests
        /// </summary>
        [HttpGet("requests/overdue")]
        public async Task<ActionResult<IEnumerable<MaintenanceRequest>>> GetOverdueRequests()
        {
            var requests = await _maintenanceService.GetOverdueRequestsAsync();
            return Ok(requests);
        }

        /// <summary>
        /// Create maintenance schedule
        /// </summary>
        [HttpPost("schedules")]
        public async Task<ActionResult<MaintenanceSchedule>> CreateSchedule([FromBody] MaintenanceSchedule schedule)
        {
            try
            {
                var createdSchedule = await _maintenanceService.CreateScheduleAsync(schedule);
                return CreatedAtAction(nameof(CreateSchedule), createdSchedule);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }

    public class CompleteRequestDto
    {
        public string CompletionNotes { get; set; }
    }

    public class AssignRequestDto
    {
        public int UserId { get; set; }
    }
}
