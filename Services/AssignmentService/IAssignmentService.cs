using Asset_Management_System_WebAPI.DTOs;

namespace Asset_Management_System_WebAPI.Interfaces
{
    public interface IAssignmentService
    {
        Task<bool> AssignAssetAsync(AssignAssetDto dto);

        Task<bool> UnassignAssetAsync(int assetId);
    }
}