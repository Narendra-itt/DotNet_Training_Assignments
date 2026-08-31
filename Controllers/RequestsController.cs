using Asset_Management_System_WebAPI.Constants;
using Asset_Management_System_WebAPI.DTOs;
using Asset_Management_System_WebAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Asset_Management_System_WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RequestsController : ControllerBase
    {
        private readonly IRequestService _requestService;

        public RequestsController(IRequestService requestService)
        {
            _requestService = requestService;
        }

        // Allows an employee to submit a request for an asset.
        // POST: api/requests
        [Authorize(Roles = "Employee")]
        [HttpPost]
        public async Task<IActionResult> RequestAsset(
            RequestAssetDto dto)
        {
            var request =
                await _requestService.RequestAssetAsync(dto);

            if (request == null)
                return BadRequest(
                    MessageConstants.AssetNotFound);

            return Ok(request);
        }

        // Retrieves all asset requests for the administrator to review.
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAllRequests()
        {
            var requests =
                await _requestService.GetAllRequestsAsync();

            return Ok(requests);
        }

        // Approves an asset request using the request ID.
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}/approve")]
        public async Task<IActionResult> ApproveRequest(int id)
        {
            var request =
                await _requestService.ApproveRequestAsync(id);

            if (request == null)
            {
                return NotFound(new
                {
                    Message = MessageConstants.AssetNotFound
                });
            }

            return Ok(new
            {
                Message = MessageConstants.AssetRequestApprovedSuccessfully,
                Request = request
            });
        }

        // Rejects an asset request using the request ID.
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}/reject")]
        public async Task<IActionResult> RejectRequest(int id)
        {
            var request =
                await _requestService.RejectRequestAsync(id);

            if (request == null)
            {
                return NotFound(new
                {
                    Message = MessageConstants.AssetNotFound
                });
            }

            return Ok(new
            {
                Message = MessageConstants.AssetRequestRejectedSuccessfully,
                Request = request
            });
        }
    }
}