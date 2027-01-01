using StudioWeddingServer.DTOs.AdminPageDTOs;

namespace StudioWeddingServer.Services.AdminPageServices.AdminPortfolioServices;

public interface IAdminPortfolioService
{
    Task<List<AdminPortfolioCategoryDto>> GetCategoriesAsync(string? search = null);
    Task<long> CreateCategoryAsync(UpsertPortfolioCategoryRequest request);
    Task UpdateCategoryAsync(long categoryId, UpsertPortfolioCategoryRequest request);
    Task DeleteCategoryAsync(long categoryId);

    Task<PagedAdminResponse<AdminAlbumDto>> GetAlbumsAsync(
        string? search, long? categoryId, string? status,
        string? sortBy, string? sortDir, int page, int pageSize);
    Task<long> CreateAlbumAsync(UpsertAlbumRequest request, Guid? actorUserId);
    Task UpdateAlbumAsync(long albumId, UpsertAlbumRequest request, Guid? actorUserId);
    Task DeleteAlbumAsync(long albumId);

    Task<List<AdminPhotoDto>> GetAlbumPhotosAsync(long albumId);
    Task<long> AddPhotoToAlbumAsync(long albumId, CreatePhotoRequest request);
    Task<int> BulkAddPhotosToAlbumAsync(long albumId, BulkCreatePhotosRequest request);
    Task UpdatePhotoAsync(long photoId, UpdatePhotoRequest request);
    Task DeletePhotoAsync(long photoId);
    Task<string> SetAlbumCoverFromPhotoAsync(long albumId, long photoId);
}
