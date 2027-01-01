using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudioWeddingServer.DTOs.AdminPageDTOs;
using StudioWeddingServer.Services.AdminPageServices.AdminPortfolioServices;

namespace StudioWeddingServer.Controllers.AdminPageControllers;

[ApiController]
[Route("api/admin/portfolio")]
[Authorize(Roles = "ADMIN,STAFF,Admin,Staff")]
public class AdminPortfolioController : ControllerBase
{
    private readonly IAdminPortfolioService _portfolioService;

    public AdminPortfolioController(IAdminPortfolioService portfolioService)
    {
        _portfolioService = portfolioService;
    }

    // ==================== CATEGORIES ====================

    [HttpGet("categories")]
    public async Task<ActionResult<object>> GetCategories([FromQuery] string? search = null)
    {
        var items = await _portfolioService.GetCategoriesAsync(search);
        return Ok(new { success = true, message = "Thành công.", items });
    }

    [HttpPost("categories")]
    public async Task<ActionResult<object>> CreateCategory([FromBody] UpsertPortfolioCategoryRequest request)
    {
        var categoryId = await _portfolioService.CreateCategoryAsync(request);
        return Ok(new { success = true, message = "Đã tạo danh mục Album mới.", categoryId });
    }

    [HttpPut("categories/{categoryId:long}")]
    public async Task<ActionResult<object>> UpdateCategory(long categoryId, [FromBody] UpsertPortfolioCategoryRequest request)
    {
        await _portfolioService.UpdateCategoryAsync(categoryId, request);
        return Ok(new { success = true, message = "Đã cập nhật danh mục Album." });
    }

    [HttpDelete("categories/{categoryId:long}")]
    public async Task<ActionResult<object>> DeleteCategory(long categoryId)
    {
        await _portfolioService.DeleteCategoryAsync(categoryId);
        return Ok(new { success = true, message = "Đã xóa danh mục Album." });
    }

    // ==================== ALBUMS ====================

    [HttpGet("albums")]
    public async Task<ActionResult<PagedAdminResponse<AdminAlbumDto>>> GetAlbums(
        [FromQuery] string? search = null,
        [FromQuery] long? categoryId = null,
        [FromQuery] string? status = "ALL",
        [FromQuery] string? sortBy = "displayOrder",
        [FromQuery] string? sortDir = "asc",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _portfolioService.GetAlbumsAsync(search, categoryId, status, sortBy, sortDir, page, pageSize);
        return Ok(result);
    }

    [HttpPost("albums")]
    public async Task<ActionResult<object>> CreateAlbum([FromBody] UpsertAlbumRequest request)
    {
        var albumId = await _portfolioService.CreateAlbumAsync(request, TryGetCurrentUserId());
        return Ok(new { success = true, message = "Đã tạo Album mới thành công.", albumId });
    }

    [HttpPut("albums/{albumId:long}")]
    public async Task<ActionResult<object>> UpdateAlbum(long albumId, [FromBody] UpsertAlbumRequest request)
    {
        await _portfolioService.UpdateAlbumAsync(albumId, request, TryGetCurrentUserId());
        return Ok(new { success = true, message = "Đã cập nhật Album." });
    }

    [HttpDelete("albums/{albumId:long}")]
    public async Task<ActionResult<object>> DeleteAlbum(long albumId)
    {
        await _portfolioService.DeleteAlbumAsync(albumId);
        return Ok(new { success = true, message = "Đã xóa Album và toàn bộ hình ảnh bên trong." });
    }

    // ==================== PHOTOS IN ALBUM ====================

    [HttpGet("albums/{albumId:long}/photos")]
    public async Task<ActionResult<object>> GetAlbumPhotos(long albumId)
    {
        var items = await _portfolioService.GetAlbumPhotosAsync(albumId);
        return Ok(new { success = true, message = "Thành công.", items });
    }

    [HttpPost("albums/{albumId:long}/photos")]
    public async Task<ActionResult<object>> AddPhotoToAlbum(long albumId, [FromBody] CreatePhotoRequest request)
    {
        var photoId = await _portfolioService.AddPhotoToAlbumAsync(albumId, request);
        return Ok(new { success = true, message = "Đã thêm hình ảnh vào Album.", photoId });
    }

    [HttpPost("albums/{albumId:long}/photos/bulk")]
    public async Task<ActionResult<object>> BulkAddPhotosToAlbum(long albumId, [FromBody] BulkCreatePhotosRequest request)
    {
        var count = await _portfolioService.BulkAddPhotosToAlbumAsync(albumId, request);
        return Ok(new { success = true, message = $"Đã thêm {count} ảnh vào Album." });
    }

    [HttpPut("photos/{photoId:long}")]
    public async Task<ActionResult<object>> UpdatePhoto(long photoId, [FromBody] UpdatePhotoRequest request)
    {
        await _portfolioService.UpdatePhotoAsync(photoId, request);
        return Ok(new { success = true, message = "Đã cập nhật thông tin hình ảnh." });
    }

    [HttpDelete("photos/{photoId:long}")]
    public async Task<ActionResult<object>> DeletePhoto(long photoId)
    {
        await _portfolioService.DeletePhotoAsync(photoId);
        return Ok(new { success = true, message = "Đã xóa hình ảnh khỏi Album." });
    }

    [HttpPut("albums/{albumId:long}/cover/{photoId:long}")]
    public async Task<ActionResult<object>> SetAlbumCoverFromPhoto(long albumId, long photoId)
    {
        var coverImageUrl = await _portfolioService.SetAlbumCoverFromPhotoAsync(albumId, photoId);
        return Ok(new { success = true, message = "Đã đặt ảnh làm ảnh bìa Album.", coverImageUrl });
    }

    private Guid? TryGetCurrentUserId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(raw, out var id) ? id : null;
    }
}
