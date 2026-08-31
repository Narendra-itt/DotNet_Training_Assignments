using Asset_Management_System_WebAPI.Constants;
using Asset_Management_System_WebAPI.DTOs;
using Asset_Management_System_WebAPI.Interfaces;
using Asset_Management_System_WebAPI.Models;
using Asset_Management_System_WebAPI.UnitOfWork;
using Asset_Management_System_WebAPI.Enums;

namespace Asset_Management_System_WebAPI.Services;

public class AssignmentService : IAssignmentService
{
    private readonly IUnitOfWork _unitOfWork;

    public AssignmentService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> AssignAssetAsync(AssignAssetDto dto)
    {
        var asset = await _unitOfWork.Assets
            .GetByIdAsync(dto.AssetId);

        var user = await _unitOfWork.Users
            .GetByIdAsync(dto.UserId);

        if (asset == null)
        {
            throw new KeyNotFoundException(
                string.Format(
                    MessageConstants.AssetNotFoundWithId,
                    dto.AssetId));
        }

        if (user == null)
        {
            throw new KeyNotFoundException(
                string.Format(
                    MessageConstants.UserNotFoundWithId,
                    dto.UserId));
        }

        if (asset.Status == AssetStatus.Assigned)
        {
            throw new InvalidOperationException(
                string.Format(
                    MessageConstants.AssetAlreadyAssignedWithId,
                    dto.AssetId));
        }

        var assignment = new AssetAssignment
        {
            AssetId = dto.AssetId,
            UserId = dto.UserId,
            AssignedAt = DateTime.UtcNow
        };

        asset.Status = AssetStatus.Assigned;
        asset.AssetAssignment = assignment;

        _unitOfWork.Assets.Update(asset);

        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<bool> UnassignAssetAsync(int assetId)
    {
        var asset = await _unitOfWork.Assets
            .GetByIdAsync(assetId);

        if (asset == null)
        {
            throw new KeyNotFoundException(
                string.Format(
                    MessageConstants.AssetNotFoundWithId,
                    assetId));
        }

        if (asset.AssetAssignment == null)
        {
            throw new InvalidOperationException(
                string.Format(
                    MessageConstants.AssetNotCurrentlyAssignedWithId,
                    assetId));
        }

        asset.AssetAssignment = null;
        asset.Status = AssetStatus.Available;

        _unitOfWork.Assets.Update(asset);

        return await _unitOfWork.SaveChangesAsync() > 0;
    }
}
