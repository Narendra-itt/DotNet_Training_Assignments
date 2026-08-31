using Asset_Management_System_WebAPI.Data;
using Asset_Management_System_WebAPI.Models;
using Asset_Management_System_WebAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Asset_Management_System_WebAPI.Enums;
using Asset_Management_System_WebAPI.DTOs;

namespace Asset_Management_System_WebAPI.Repositories
{
    public class AssetRepository : IAssetRepository
    {
        private readonly AssetDbContext _context;

        public AssetRepository(AssetDbContext context)
        {
            _context = context;
        }

        public async Task<List<AssetResponseDto>> GetAllAsync()

        {
            return await _context.Assets
                .Select(a => new AssetResponseDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    SerialNumber = a.SerialNumber,
                    AssetType = a.AssetType,
                    Status = a.Status,

                    AssignedUserId = a.AssetAssignment != null
    ? a.AssetAssignment.UserId
    : null

                })
                .ToListAsync();
        }
        public async Task<List<AssetResponseDto>> GetAvailableAssets()
        {
            return await _context.Assets
                .Where(a => a.Status == AssetStatus.Available)
                .Select(a => new AssetResponseDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    SerialNumber = a.SerialNumber,
                    AssetType = a.AssetType,
                    Status = a.Status,

                    AssignedUserId = a.AssetAssignment != null
    ? a.AssetAssignment.UserId
    : null

                })
                .ToListAsync();
        }


        public async Task<Asset?> GetByIdAsync(int id)
        {
            return await _context.Assets
                .Include(a => a.AssetAssignment)
                    .ThenInclude(aa => aa.User)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<List<Asset>> SearchAsync(string search)
        {
            return await _context.Assets
                .Include(a => a.AssetAssignment)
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
