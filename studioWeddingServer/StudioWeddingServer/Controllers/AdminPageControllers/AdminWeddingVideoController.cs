using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudioWeddingServer.DTOs.AdminPageDTOs;
using StudioWeddingServer.Services.AdminPageServices.AdminWeddingVideoServices;

namespace StudioWeddingServer.Controllers.AdminPageControllers;

[ApiController]
[Route("api/admin/videos")]
[Authorize(Roles = "ADMIN,STAFF,Admin,Staff")]
public class AdminWeddingVideoController : ControllerBase
{
    private readonly IAdminWeddingVideoService _videoService;

    public AdminWeddingVideoController(IAdminWeddingVideoService videoService)
    {
        _videoService = videoService;
    }

    // ==================== WEDDING VIDEOS CRUD ====================

    [HttpGet]
    public async Task<ActionResult<PagedAdminResponse<AdminWeddingVideoRowDto>>> GetVideos(
        [FromQuery] string? search = null,
        [FromQuery] long? categoryId = null,
        [FromQuery] string? source = "ALL",
        [FromQuery] string? status = "ALL",
        [FromQuery] string? sortBy = "displayOrder",
        [FromQuery] string? sortDir = "asc",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _videoService.GetVideosAsync(search, categoryId, source, status, sortBy, sortDir, page, pageSize);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateVideo([FromBody] SaveWeddingVideoRequest request)
    {
        var (videoId, slug) = await _videoService.CreateVideoAsync(request, TryGetCurrentUserId());
        return Ok(new { success = true, message = "Đã thêm video cưới mới.", videoId, slug });
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> UpdateVideo(long id, [FromBody] SaveWeddingVideoRequest request)
    {
        await _videoService.UpdateVideoAsync(id, request, TryGetCurrentUserId());
        return Ok(new { success = true, message = "Đã cập nhật video cưới." });
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> DeleteVideo(long id)
    {
        await _videoService.DeleteVideoAsync(id);
        return Ok(new { success = true, message = "Đã xóa video cưới." });
    }

    // ==================== VIDEO CATEGORIES CRUD ====================

    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories()
    {
        var items = await _videoService.GetCategoriesAsync();
        return Ok(new { success = true, items });
    }

    [HttpPost("categories")]
    public async Task<IActionResult> CreateCategory([FromBody] SaveVideoCategoryRequest request)
    {
        var categoryId = await _videoService.CreateCategoryAsync(request);
        return Ok(new { success = true, message = "Đã thêm danh mục video.", categoryId });
    }

    [HttpPut("categories/{id:long}")]
    public async Task<IActionResult> UpdateCategory(long id, [FromBody] SaveVideoCategoryRequest request)
    {
        await _videoService.UpdateCategoryAsync(id, request);
        return Ok(new { success = true, message = "Đã cập nhật danh mục video." });
    }

    [HttpDelete("categories/{id:long}")]
    public async Task<IActionResult> DeleteCategory(long id)
    {
        await _videoService.DeleteCategoryAsync(id);
        return Ok(new { success = true, message = "Đã xóa danh mục video." });
    }

    // ==================== ALBUM OPTIONS FOR LINKING ====================

    [HttpGet("album-options")]
    public async Task<IActionResult> GetAlbumOptions()
    {
        var items = await _videoService.GetAlbumOptionsAsync();
        return Ok(new { success = true, items });
    }

    private Guid? TryGetCurrentUserId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(raw, out var id) ? id : null;
    }
}
