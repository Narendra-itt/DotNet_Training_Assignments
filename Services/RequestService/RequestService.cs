using Asset_Management_System_WebAPI.DTOs;
using Asset_Management_System_WebAPI.Interfaces;
using Asset_Management_System_WebAPI.Models;
using Asset_Management_System_WebAPI.UnitOfWork;
using Asset_Management_System_WebAPI.Enums;
using Asset_Management_System_WebAPI.Constants;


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

    public async Task<List<AssetRequest>> GetAllRequestsAsync()
    {
        return await _unitOfWork.AssetRequests.GetAllAsync();
    }

    public async Task<AssetRequest?> ApproveRequestAsync(int requestId)
    {
        var request = await _unitOfWork.AssetRequests.GetByIdAsync(requestId);

        if (request == null)
            return null;

        if (request.Status == RequestStatus.Approved)
        {
            throw new InvalidOperationException(
                MessageConstants.AssetRequestAlreadyApproved);
        }

        if (request.Status == RequestStatus.Rejected)
        {
            throw new InvalidOperationException(
                MessageConstants.RejectedRequestCannotBeApproved);
        }

        var asset = await _unitOfWork.Assets.GetByIdAsync(request.AssetId);

        if (asset == null)
        {
            throw new KeyNotFoundException(
                MessageConstants.AssetNotFound);
        }

        if (asset.Status == AssetStatus.Assigned)
        {
            throw new InvalidOperationException(
                 MessageConstants.AssetAlreadyAssignedWithId);
        }

        var assignment = new AssetAssignment
        {
            AssetId = asset.Id,
            UserId = request.UserId,
            AssignedAt = DateTime.UtcNow
        };

        asset.AssetAssignment = assignment;
        asset.Status = AssetStatus.Assigned;

        request.Status = RequestStatus.Approved;

        _unitOfWork.Assets.Update(asset);
        _unitOfWork.AssetRequests.Update(request);

        await _unitOfWork.SaveChangesAsync();

        return request;
    }

    public async Task<AssetRequest?> RejectRequestAsync(int requestId)
    {
        var request =
            await _unitOfWork.AssetRequests.GetByIdAsync(requestId);

        if (request == null)
            return null;

        if (request.Status == RequestStatus.Rejected)
            throw new InvalidOperationException(
                MessageConstants.AssetRequestAlreadyRejected);

        if (request.Status == RequestStatus.Approved)
            throw new InvalidOperationException(
               MessageConstants.ApprovedRequestCannotBeRejected);

        request.Status = RequestStatus.Rejected;

        _unitOfWork.AssetRequests.Update(request);

        await _unitOfWork.SaveChangesAsync();

        return request;
    }
}
