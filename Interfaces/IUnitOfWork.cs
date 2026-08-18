using Asset_Management_System_WebAPI.Repositories.Interfaces;

namespace Asset_Management_System_WebAPI.UnitOfWork
{
    public interface IUnitOfWork
    {
        IAssetRepository Assets { get; }

        IUserRepository Users { get; }

        IAssetRequestRepository AssetRequests { get; }

        Task<int> SaveChangesAsync();
    }
}