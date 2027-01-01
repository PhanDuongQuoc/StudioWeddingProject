using StudioWeddingServer.DTOs.AdminPageDTOs;

namespace StudioWeddingServer.Services.AdminPageServices.AdminWeddingVideoServices;

public interface IAdminWeddingVideoService
{
    Task<PagedAdminResponse<AdminWeddingVideoRowDto>> GetVideosAsync(
        string? search, long? categoryId, string? source, string? status,
        string? sortBy, string? sortDir, int page, int pageSize);
    Task<(long VideoId, string Slug)> CreateVideoAsync(SaveWeddingVideoRequest request, Guid? actorUserId);
    Task UpdateVideoAsync(long id, SaveWeddingVideoRequest request, Guid? actorUserId);
    Task DeleteVideoAsync(long id);

    Task<List<AdminVideoCategoryRowDto>> GetCategoriesAsync();
    Task<long> CreateCategoryAsync(SaveVideoCategoryRequest request);
    Task UpdateCategoryAsync(long id, SaveVideoCategoryRequest request);
    Task DeleteCategoryAsync(long id);

    Task<List<AdminAlbumOptionDto>> GetAlbumOptionsAsync();
}
