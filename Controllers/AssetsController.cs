using Asset_Management_System_WebAPI.DTOs;
using Asset_Management_System_WebAPI.Models;
using Asset_Management_System_WebAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Asset_Management_System_WebAPI.Constants;
using Microsoft.AspNetCore.Authorization;

namespace Asset_Management_System_WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AssetsController : ControllerBase
    {
        private readonly IAssetService _assetService;

        public AssetsController(IAssetService assetService)
        {
            _assetService = assetService;
        }

        // Retrieves all assets from the system. 
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var assets = await _assetService.GetAllAssetsAsync();

            return Ok(assets);
        }

        // Retrieves all assets that are currently available for assignment.
        [Authorize(Roles = "Admin,Employee")]
        [HttpGet("available")]
        public async Task<IActionResult> GetAvailableAssets()
        {
            var assets = await _assetService.GetAvailableAssets();

            if (assets == null)
            {
                return NotFound(MessageConstants.NoAvailableAsset);
            }

            return Ok(assets);
        }

        // Retrieves a specific asset using its ID.
        [Authorize(Roles = "Admin")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var asset = await _assetService.GetAssetByIdAsync(id);

            if (asset == null)
                return NotFound(MessageConstants.AssetNotFound);

            return Ok(asset);
        }

        // Searches for assets based on the provided search text.
        [Authorize(Roles = "Admin,Employee")]
        [HttpGet("search")]
        public async Task<IActionResult> Search(string search)
        {
            var assets =
                await _assetService.SearchAssetAsync(search);

            return Ok(assets);
        }

        // Creates a new asset using the provided asset details.
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(CreateAssetDto dto)
        {
            var asset =
                await _assetService.CreateAssetAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = asset.Id },
                asset);
        }

        // Updates an existing asset using its ID and the provided details.
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateAssetDto dto)
        {
            var asset =
                await _assetService.UpdateAssetAsync(id, dto);

            if (asset == null)
                return NotFound(MessageConstants.AssetNotFound);

            return Ok(new
            {
                Message = MessageConstants.AssetUpdatedSuccessfully,
                Asset = asset
            });
        }

        // Deletes an asset from the system using its ID.
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _assetService.DeleteAssetAsync(id);

            if (!result.Success)
            {
                if (result.Message == MessageConstants.AssetNotFound)
                    return NotFound(result.Message);

                return BadRequest(result.Message);
            }

            return Ok(result.Message);
        }
    }
}
