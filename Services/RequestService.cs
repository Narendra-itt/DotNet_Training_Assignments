using Asset_Management_System_WebAPI.DTOs;
using Asset_Management_System_WebAPI.Interfaces;
using Asset_Management_System_WebAPI.Models;
using Asset_Management_System_WebAPI.UnitOfWork;


namespace Asset_Management_System_WebAPI.Services;

public class RequestService : IRequestService
{
    private readonly IUnitOfWork _unitOfWork;

    public RequestService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<AssetRequest?> RequestAssetAsync(RequestAssetDto dto)
    {
        var request = new AssetRequest
        {
            AssetId = dto.AssetId,
            UserId = dto.Id,
            Reason = dto.Reason
        };

        await _unitOfWork.AssetRequests.AddAsync(request);
        await _unitOfWork.SaveChangesAsync();

        return request;
    }
}
