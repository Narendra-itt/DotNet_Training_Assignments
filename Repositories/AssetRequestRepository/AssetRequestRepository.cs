using Asset_Management_System_WebAPI.Data;
using Asset_Management_System_WebAPI.Models;
using Asset_Management_System_WebAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Asset_Management_System_WebAPI.Repositories
{
    public class AssetRequestRepository : IAssetRequestRepository
    {
        private readonly AssetDbContext _context;

        public AssetRequestRepository(AssetDbContext context)
        {
            _context = context;
        }


        public async Task<List<AssetRequest>> GetAllAsync()
        {
            return await _context.AssetRequests
                .Include(r => r.Asset)
                .Include(r => r.User)
                .ToListAsync();
        }

        public async Task<AssetRequest?> GetByIdAsync(int id)
        {
            return await _context.AssetRequests
                .Include(r => r.Asset)
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<List<AssetRequest>> GetByAssetIdAsync(int assetId)
        {
            return await _context.AssetRequests
                .Where(r => r.AssetId == assetId)
                .ToListAsync();
        }

        public async Task<List<AssetRequest>> GetByUserIdAsync(int userId)
        {
            return await _context.AssetRequests
                .Where(r => r.UserId == userId)
                .ToListAsync();
        }

        public async Task AddAsync(AssetRequest request)
        {
            await _context.AssetRequests.AddAsync(request);
        }

        public void Update(AssetRequest request)
        {
            _context.AssetRequests.Update(request);
        }

        public void Delete(AssetRequest request)
        {
            _context.AssetRequests.Remove(request);
        }
    }
}