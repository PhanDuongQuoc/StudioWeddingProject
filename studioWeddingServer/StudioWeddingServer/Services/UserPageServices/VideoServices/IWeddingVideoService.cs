using StudioWeddingServer.DTOs.UserPageDTOs.VideoDTOs;

namespace StudioWeddingServer.Services.UserPageServices.VideoServices;

public interface IWeddingVideoService
{
    Task<List<VideoCategoryDto>> GetActiveCategoriesAsync();
    Task<List<WeddingVideoCardDto>> GetActiveVideosAsync(string? categorySlug = null, string? search = null, bool featuredOnly = false);
    Task<WeddingVideoDetailDto?> GetVideoDetailBySlugAsync(string slug);
}
