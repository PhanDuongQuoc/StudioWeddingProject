using StudioWeddingServer.DTOs.AdminPageDTOs;

namespace StudioWeddingServer.Services.AdminPageServices.AdminReviewServices;

public interface IAdminReviewService
{
    Task<PagedAdminResponse<AdminReviewRowDto>> GetReviewsAsync(
        string? approval, short? rating, string? search,
        string? sortBy, string? sortDir, int page, int pageSize);
    Task<string> SetApprovalAsync(long reviewId, UpdateReviewApprovalRequest request);
    Task DeleteReviewAsync(long reviewId);
}
