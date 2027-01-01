using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudioWeddingServer.DTOs.AdminPageDTOs;
using StudioWeddingServer.Services.AdminPageServices.AdminBannerServices;

namespace StudioWeddingServer.Controllers.AdminPageControllers;

[ApiController]
[Route("api/admin/banner")]
[Authorize(Roles = "ADMIN,STAFF,Admin,Staff")]
public class AdminBannerController : ControllerBase
{
    private readonly IAdminBannerService _bannerService;

    public AdminBannerController(IAdminBannerService bannerService)
    {
        _bannerService = bannerService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedAdminResponse<AdminBannerDto>>> GetBanners(
        [FromQuery] string? search = null,
        [FromQuery] string? status = "ALL",
        [FromQuery] string? sortBy = "displayOrder",
        [FromQuery] string? sortDir = "asc",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _bannerService.GetBannersAsync(search, status, sortBy, sortDir, page, pageSize);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<object>> CreateBanner([FromBody] UpsertBannerRequest request)
    {
        var bannerId = await _bannerService.CreateBannerAsync(request);
        return Ok(new { success = true, message = "Đã tạo Banner mới.", bannerId });
    }

    [HttpPut("{bannerId:long}")]
    public async Task<ActionResult<object>> UpdateBanner(long bannerId, [FromBody] UpsertBannerRequest request)
    {
        await _bannerService.UpdateBannerAsync(bannerId, request);
        return Ok(new { success = true, message = "Đã cập nhật Banner." });
    }

    [HttpDelete("{bannerId:long}")]
    public async Task<ActionResult<object>> DeleteBanner(long bannerId)
    {
        await _bannerService.DeleteBannerAsync(bannerId);
        return Ok(new { success = true, message = "Đã xóa Banner và toàn bộ ảnh đi kèm." });
    }

    // ==================== BANNER IMAGES ====================

    [HttpGet("{bannerId:long}/images")]
    public async Task<ActionResult<object>> GetBannerImages(long bannerId)
    {
        var items = await _bannerService.GetBannerImagesAsync(bannerId);
        return Ok(new { success = true, message = "Thành công.", items });
    }

    [HttpPost("{bannerId:long}/images")]
    public async Task<ActionResult<object>> AddBannerImage(long bannerId, [FromBody] UpsertImageBannerRequest request)
    {
        var imageBannerId = await _bannerService.AddBannerImageAsync(bannerId, request);
        return Ok(new { success = true, message = "Đã thêm ảnh cho Banner.", imageBannerId });
    }

    [HttpPut("images/{imageBannerId:long}")]
    public async Task<ActionResult<object>> UpdateBannerImage(long imageBannerId, [FromBody] UpsertImageBannerRequest request)
    {
        await _bannerService.UpdateBannerImageAsync(imageBannerId, request);
        return Ok(new { success = true, message = "Đã cập nhật ảnh Banner." });
    }

    [HttpDelete("images/{imageBannerId:long}")]
    public async Task<ActionResult<object>> DeleteBannerImage(long imageBannerId)
    {
        await _bannerService.DeleteBannerImageAsync(imageBannerId);
        return Ok(new { success = true, message = "Đã xóa ảnh Banner." });
    }
}
