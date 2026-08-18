using Asset_Management_System_WebAPI.Constants;
using Asset_Management_System_WebAPI.DTOs;
using Asset_Management_System_WebAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;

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

        // POST: api/requests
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
    }
}