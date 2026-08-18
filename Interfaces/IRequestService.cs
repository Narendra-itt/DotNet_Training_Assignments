using Asset_Management_System_WebAPI.DTOs;
using Asset_Management_System_WebAPI.Models;

namespace Asset_Management_System_WebAPI.Interfaces
{
    public interface IRequestService
    {
        Task<AssetRequest?> RequestAssetAsync(RequestAssetDto dto);
    }
}