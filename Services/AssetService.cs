using Asset_Management_System_WebAPI.Constants;
using Asset_Management_System_WebAPI.DTOs;
using Asset_Management_System_WebAPI.Enums;
using Asset_Management_System_WebAPI.Interfaces;
using Asset_Management_System_WebAPI.Models;
using Asset_Management_System_WebAPI.UnitOfWork;

namespace Asset_Management_System_WebAPI.Services;

public class AssetService : IAssetService
{
    private readonly IUnitOfWork _unitOfWork;

    public AssetService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<Asset>> GetAllAssetsAsync()
    {
        return await _unitOfWork.Assets.GetAllAsync();
    }

    public async Task<Asset?> GetAssetByIdAsync(int id)
    {
        return await _unitOfWork.Assets.GetByIdAsync(id);
    }

    public async Task<List<Asset>> SearchAssetAsync(string search)
    {
        return await _unitOfWork.Assets.SearchAsync(search);
    }

    public async Task<Asset> CreateAssetAsync(CreateAssetDto dto)
    {
        var asset = new Asset
        {
            Name = dto.Name,
            
            AssetType = dto.AssetType,
            Status = Enums.AssetStatus.Available
        };

        await _unitOfWork.Assets.AddAsync(asset);
        await _unitOfWork.SaveChangesAsync();

        return asset;
    }

    public async Task<Asset?> UpdateAssetAsync(int id, UpdateAssetDto dto)
    {
        var asset = await _unitOfWork.Assets.GetByIdAsync(id);

        if (asset == null)
            return null;

        asset.Name = dto.Name;
      

        _unitOfWork.Assets.Update(asset);

        await _unitOfWork.SaveChangesAsync();

        return asset;
    }

    public async Task<(bool Success, string Message)> DeleteAssetAsync(int id)
    {
        var asset = await _unitOfWork.Assets.GetByIdAsync(id);

        if (asset == null)
            return (false, MessageConstants.AssetNotFound);

        if (asset.Status == AssetStatus.Assigned)
            return (false, MessageConstants.AssetAssigned);

        _unitOfWork.Assets.Delete(asset);

        var deleted = await _unitOfWork.SaveChangesAsync() > 0;

        if (!deleted)
            return (false, MessageConstants.AssetDeleteFailed);

        return (true, MessageConstants.AssetDeletedSuccessfully);
    }

}
