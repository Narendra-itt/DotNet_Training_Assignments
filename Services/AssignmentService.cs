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
        var asset = await _unitOfWork.Assets.GetByIdAsync(dto.AssetId);
        var user = await _unitOfWork.Users.GetByIdAsync(dto.UserId);

        if (asset == null || user == null)
            return false;

       
        asset.Status = AssetStatus.Assigned;

        _unitOfWork.Assets.Update(asset);

      
        var assignment = new AssetAssignment
        {
            AssetId = dto.AssetId,
            UserId = dto.UserId,
            AssignedAt = DateTime.UtcNow
        };
asset.AssetAssignments.Add(assignment);

        _unitOfWork.Assets.Update(asset);

        await _unitOfWork.SaveChangesAsync();

        return true;
    }


    public async Task<bool> UnassignAssetAsync(int assetId)
    {
        var asset = await _unitOfWork.Assets.GetByIdAsync(assetId);

        if (asset == null)
            return false;

        var assignment = asset.AssetAssignments.FirstOrDefault();

        if (assignment != null)
        {
            asset.AssetAssignments.Remove(assignment);
        }

        asset.Status = AssetStatus.Available;

        _unitOfWork.Assets.Update(asset);

        return await _unitOfWork.SaveChangesAsync() > 0;
    }
}
