using Asset_Management_System_WebAPI.Models;

namespace Asset_Management_System_WebAPI.Repositories.Interfaces
{
    public interface IAssetRequestRepository
    {
        Task<AssetRequest?> GetByIdAsync(int id);

        Task<List<AssetRequest>> GetAllAsync();


        Task<List<AssetRequest>> GetByAssetIdAsync(int assetId);

        Task<List<AssetRequest>> GetByUserIdAsync(int userId);

        Task AddAsync(AssetRequest request);

        void Update(AssetRequest request);

        void Delete(AssetRequest request);
    }
}