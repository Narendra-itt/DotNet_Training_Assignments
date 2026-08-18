using Asset_Management_System_WebAPI.Models;

namespace Asset_Management_System_WebAPI.Repositories.Interfaces
{
    public interface IAssetRepository
    {
        Task<List<Asset>> GetAllAsync();
        Task<List<Asset>> GetAvailableAssets();

        Task<Asset?> GetByIdAsync(int id);

        Task<List<Asset>> SearchAsync(string search);

        Task AddAsync(Asset asset);

        void Update(Asset asset);

        void Delete(Asset asset);
    }
}