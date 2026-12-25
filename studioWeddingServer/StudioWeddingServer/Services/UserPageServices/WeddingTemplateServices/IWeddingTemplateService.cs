using StudioWeddingServer.DTOs.UserPageDTOs.WeddingTemplateDTOs;

namespace StudioWeddingServer.Services.UserPageServices.WeddingTemplateServices;

public interface IWeddingTemplateService
{
    Task<List<WeddingTemplateItemDto>> GetActiveTemplatesAsync();
    Task<List<UserStudioPhotoOptionDto>> GetStudioGalleryPhotosAsync(int limit = 48);

    Task<List<CoupleWeddingSummaryDto>> GetMyWeddingsAsync(Guid userId);
    Task<CoupleWeddingDetailDto?> GetMyWeddingByIdAsync(Guid userId, long weddingId);
    Task<(bool Success, string Message, CoupleWeddingDetailDto? Data)> CreateMyWeddingAsync(Guid userId, CreateCoupleWeddingRequest request);
    Task<(bool Success, string Message, CoupleWeddingDetailDto? Data)> UpdateMyWeddingAsync(Guid userId, long weddingId, UpdateCoupleWeddingRequest request);
    Task<(bool Success, string Message)> DeleteMyWeddingAsync(Guid userId, long weddingId);

    Task<CoupleWeddingGuestsDashboardDto?> GetMyWeddingGuestsAsync(Guid userId, long weddingId);
    Task<(bool Success, string Message)> ToggleWishVisibilityAsync(Guid userId, long weddingId, long wishId, bool isVisible);
    Task<(bool Success, string Message)> DeleteRsvpAsync(Guid userId, long weddingId, long rsvpId);

    Task<PublicWeddingInvitationDto?> GetPublicInvitationAsync(string slug, Guid? viewerUserId);
    Task<(bool Success, string Message, WeddingRsvpItemDto? Data)> SubmitPublicRsvpAsync(string slug, SubmitWeddingRsvpRequest request);
    Task<(bool Success, string Message, WeddingWishItemDto? Data)> SubmitPublicWishAsync(string slug, SubmitWeddingWishRequest request);
}
