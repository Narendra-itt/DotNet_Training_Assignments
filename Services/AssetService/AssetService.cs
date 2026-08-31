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

    public async Task<List<AssetResponseDto>> GetAllAssetsAsync()
    {
        return await _unitOfWork.Assets.GetAllAsync();
    }
    public async Task<List<AssetResponseDto>> GetAvailableAssets()
    {
        return await _unitOfWork.Assets.GetAvailableAssets();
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
        Asset asset;

        switch (dto.AssetType)
        {
            case AssetType.Book:
                if (string.IsNullOrWhiteSpace(dto.Author))
                    throw new ArgumentException(MessageConstants.AuthorRequiredForBook);

                if (!dto.DateOfPublish.HasValue)
                    throw new ArgumentException(MessageConstants.DateOfPublishRequiredForBook);

                asset = new Book
                {
                    Name = dto.Name,
                    SerialNumber = dto.SerialNumber,
                    AssetType = dto.AssetType,
                    Status = AssetStatus.Available,

                    Author = dto.Author,
                    DateOfPublish = dto.DateOfPublish.Value
                };
                break;

            case AssetType.Hardware:

                if (string.IsNullOrWhiteSpace(dto.Manufacturer))
                    throw new ArgumentException(MessageConstants.ManufacturerRequiredForHardware);

                if (string.IsNullOrWhiteSpace(dto.Model))
                    throw new ArgumentException(MessageConstants.ModelRequiredForHardware);

                if (!dto.PurchaseDate.HasValue)
                    throw new ArgumentException(MessageConstants.PurchaseDateRequiredForHardware);

                asset = new Hardware
                {
                    Name = dto.Name,
                    SerialNumber = dto.SerialNumber,
                    AssetType = dto.AssetType,
                    Status = AssetStatus.Available,

                    Manufacturer = dto.Manufacturer,
                    Model = dto.Model,
                    PurchaseDate = dto.PurchaseDate.Value
                };

                break;

            case AssetType.SoftwareLicense:
                asset = new SoftwareLicense
                {
                    Name = dto.Name,
                    SerialNumber = dto.SerialNumber,
                    AssetType = dto.AssetType,
                    Status = AssetStatus.Available,

                    LicenseKey = dto.LicenseKey,
                    ExpiryDate = dto.ExpiryDate
                };
                break;

            default:
                throw new ArgumentException(MessageConstants.InvalidAssetType);
        }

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
