using StudioWeddingServer.DTOs.UserPageDTOs.ReviewDTOs;

namespace StudioWeddingServer.Services.UserPageServices.ReviewServices;

public interface IReviewService
{
    Task<ReviewActionResponse> CreateReviewAsync(Guid userId, CreateReviewRequest request);
    Task<ReviewListResponseDto> GetPublicReviewsAsync(long? packageId, long? serviceId, short? rating, int page = 1, int pageSize = 6);
}
