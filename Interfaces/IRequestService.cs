using Asset_Management_System_WebAPI.DTOs;
using Asset_Management_System_WebAPI.Models;

namespace Asset_Management_System_WebAPI.Interfaces
{
    public interface IRequestService
    {
        Task<AssetRequest?> RequestAssetAsync(RequestAssetDto dto);

        Task<List<AssetRequest>> GetAllRequestsAsync();

        Task<AssetRequest?> ApproveRequestAsync(int requestId);

        Task<AssetRequest?> RejectRequestAsync(int requestId);
    }
}