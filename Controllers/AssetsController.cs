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

        // GET: api/assets
        [Authorize(Roles ="Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var assets = await _assetService.GetAllAssetsAsync();

            return Ok(assets);
        }

        [Authorize(Roles = "Admin,Employee")]
        [HttpGet("available")]
        public async Task<IActionResult> GetAvailableAssets()
        {
            var assets = await _assetService.GetAvailableAssets();

            if(assets == null)
            {
                return NotFound(MessageConstants.NoAvailableAsset);
            }

            return Ok(assets);
        }

        // GET: api/assets/1
        [Authorize(Roles = "Admin")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var asset = await _assetService.GetAssetByIdAsync(id);

            if (asset == null)
                return NotFound(MessageConstants.AssetNotFound);

            return Ok(asset);
        }

        [Authorize(Roles = "Admin,Employee")]
        [HttpGet("search")]
        public async Task<IActionResult> Search(string search)
        {
            var assets =
                await _assetService.SearchAssetAsync(search);

            return Ok(assets);
        }

        // POST: api/assets
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(
            CreateAssetDto dto)
        {
            var asset =
                await _assetService.CreateAssetAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = asset.Id },
                asset);
        }

        // PUT: api/assets/1
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            UpdateAssetDto dto)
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

        // DELETE: api/assets/1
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