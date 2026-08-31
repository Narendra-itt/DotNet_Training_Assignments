using Asset_Management_System_WebAPI.Models;
using Asset_Management_System_WebAPI.DTOs;

namespace Asset_Management_System_WebAPI.Repositories.Interfaces
{
    public interface IAssetRepository
    {
        Task<List<AssetResponseDto>> GetAllAsync();

        Task<List<AssetResponseDto>> GetAvailableAssets();

        Task<Asset?> GetByIdAsync(int id);

        Task<List<Asset>> SearchAsync(string search);

        Task AddAsync(Asset asset);

        void Update(Asset asset);

        void Delete(Asset asset);
    }
}