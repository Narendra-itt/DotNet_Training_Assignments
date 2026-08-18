using Asset_Management_System_WebAPI.Data;
using Asset_Management_System_WebAPI.Models;
using Asset_Management_System_WebAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Asset_Management_System_WebAPI.Enums;

namespace Asset_Management_System_WebAPI.Repositories
{
    public class AssetRepository : IAssetRepository
    {
        private readonly AssetDbContext _context;

        public AssetRepository(AssetDbContext context)
        {
            _context = context;
        }

        public async Task<List<Asset>> GetAllAsync()
        {
            return await _context.Assets
                .Include(a => a.AssetAssignments)
                .ThenInclude(a => a.User)
                .Include(a => a.AssetRequests)
                .ToListAsync();
        }
        public async Task<List<Asset>> GetAvailableAssets()
        {
            return await _context.Assets
                .Where(a => a.Status == AssetStatus.Available)
                .Include(a => a.AssetAssignments)
                    .ThenInclude(a => a.User)
                .Include(a => a.AssetRequests)
                .ToListAsync();
        }


        public async Task<Asset?> GetByIdAsync(int id)
        {
            return await _context.Assets
                .Include(a => a.AssetAssignments)
                    .ThenInclude(aa => aa.User)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<List<Asset>> SearchAsync(string search)
        {
            return await _context.Assets
                .Include(a => a.AssetAssignments)
                    .ThenInclude(aa => aa.User)
                .Where(a =>
                    a.Name.Contains(search) ||
                    a.SerialNumber.Contains(search))
                .ToListAsync();
        }

        public async Task AddAsync(Asset asset)
        {
            await _context.Assets.AddAsync(asset);
        }

        public void Update(Asset asset)
        {
            _context.Assets.Update(asset);
        }

        public void Delete(Asset asset)
        {
            _context.Assets.Remove(asset);
        }
    }
}
