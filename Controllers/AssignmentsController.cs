using Asset_Management_System_WebAPI.Constants;
using Asset_Management_System_WebAPI.DTOs;
using Microsoft.AspNetCore.Authorization;
using Asset_Management_System_WebAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Asset_Management_System_WebAPI.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/[controller]")]
    public class AssignmentsController : ControllerBase
    {
        private readonly IAssignmentService _assignmentService;

        public AssignmentsController(
            IAssignmentService assignmentService)
        {
            _assignmentService = assignmentService;
        }

        // Assigns an asset to an employee using the provided assignment details.
        // POST: api/assignments/assign
        [HttpPost("assign")]
        public async Task<IActionResult> Assign(
            AssignAssetDto dto)
        {
            var result =
                await _assignmentService.AssignAssetAsync(dto);

            if (!result)
                return BadRequest(
                   MessageConstants.AssetAssignmentAlreadyExists);

            return Ok(MessageConstants.AssetAssignedSuccessfully);
        }

        // Unassigns an asset from the employee using the asset ID.
        // POST: api/assignments/unassign/1
        [HttpPost("unassign/{assetId}")]
        public async Task<IActionResult> Unassign(int assetId)
        {
            var result =
                await _assignmentService.UnassignAssetAsync(assetId);

            if (!result)
                return NotFound(MessageConstants.AssetNotFound);

            return Ok(MessageConstants.AssetUnassignedSuccessfully);
        }
    }
}
