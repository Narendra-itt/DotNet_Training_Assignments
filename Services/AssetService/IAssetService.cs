using Asset_Management_System_WebAPI.DTOs;
using Asset_Management_System_WebAPI.Models;

namespace Asset_Management_System_WebAPI.Interfaces
{
    public interface IAssetService
    {
         Task<List<AssetResponseDto>> GetAllAssetsAsync();
        Task<List<AssetResponseDto>> GetAvailableAssets();

        Task<Asset?> GetAssetByIdAsync(int id);

        Task<List<Asset>> SearchAssetAsync(string search);

        Task<Asset> CreateAssetAsync(CreateAssetDto dto);

        Task<Asset?> UpdateAssetAsync(int id, UpdateAssetDto dto);

        Task<(bool Success, string Message)> DeleteAssetAsync(int id);

    }
}