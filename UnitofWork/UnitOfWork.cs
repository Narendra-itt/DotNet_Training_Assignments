using Asset_Management_System_WebAPI.Data;
using Asset_Management_System_WebAPI.Repositories;
using Asset_Management_System_WebAPI.Repositories.Interfaces;
using Asset_Management_System_WebAPI.Interfaces;

namespace Asset_Management_System_WebAPI.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AssetDbContext _context;

        public IAssetRepository Assets { get; }

        public IUserRepository Users { get; }

        public IAssetRequestRepository AssetRequests { get; }

        public UnitOfWork(
            AssetDbContext context,
            IAssetRepository assetRepository,
            IUserRepository userRepository,
            IAssetRequestRepository assetRequestRepository)
        {
            _context = context;

            Assets = assetRepository;
            Users = userRepository;
            AssetRequests = assetRequestRepository;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}