using StudioWeddingServer.DTOs.AdminPageDTOs;

namespace StudioWeddingServer.Services.AdminPageServices.AdminBannerServices;

public interface IAdminBannerService
{
    Task<PagedAdminResponse<AdminBannerDto>> GetBannersAsync(
        string? search, string? status, string? sortBy, string? sortDir, int page, int pageSize);
    Task<long> CreateBannerAsync(UpsertBannerRequest request);
    Task UpdateBannerAsync(long bannerId, UpsertBannerRequest request);
    Task DeleteBannerAsync(long bannerId);

    Task<List<AdminImageBannerDto>> GetBannerImagesAsync(long bannerId);
    Task<long> AddBannerImageAsync(long bannerId, UpsertImageBannerRequest request);
    Task UpdateBannerImageAsync(long imageBannerId, UpsertImageBannerRequest request);
    Task DeleteBannerImageAsync(long imageBannerId);
}
