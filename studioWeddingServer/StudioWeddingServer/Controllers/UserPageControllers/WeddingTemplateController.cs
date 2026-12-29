using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudioWeddingServer.DTOs.UserPageDTOs.WeddingTemplateDTOs;
using StudioWeddingServer.Services.UserPageServices.WeddingTemplateServices;

namespace StudioWeddingServer.Controllers.UserPageControllers;

[ApiController]
public class WeddingTemplateController : ControllerBase
{
    private static readonly HashSet<string> AllowedImageExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp"
    };

    private readonly IWeddingTemplateService _service;
    private readonly IWebHostEnvironment _env;

    public WeddingTemplateController(
        IWeddingTemplateService service,
        IWebHostEnvironment env)
    {
        _service = service;
        _env = env;
    }

    // ==================== PUBLIC CATALOG & INVITATION ====================

    [HttpGet("api/wedding-templates")]
    [AllowAnonymous]
    public async Task<ActionResult<List<WeddingTemplateItemDto>>> GetTemplates()
    {
        var items = await _service.GetActiveTemplatesAsync();
        return Ok(items);
    }

    [HttpGet("api/wedding-templates/studio-photos")]
    [Authorize]
    public async Task<ActionResult<List<UserStudioPhotoOptionDto>>> GetStudioPhotos([FromQuery] int limit = 48)
    {
        var items = await _service.GetStudioGalleryPhotosAsync(limit);
        return Ok(items);
    }

    [HttpPost("api/wedding-templates/upload-photo")]
    [Authorize]
    [RequestSizeLimit(8 * 1024 * 1024)]
    public async Task<IActionResult> UploadCouplePhoto(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest(new { success = false, message = "Vui lòng chọn tệp hình ảnh." });

        var ext = Path.GetExtension(file.FileName);
        if (!AllowedImageExtensions.Contains(ext))
            return BadRequest(new { success = false, message = "Chỉ chấp nhận ảnh .jpg, .jpeg, .png, .webp." });

        var webRoot = string.IsNullOrWhiteSpace(_env.WebRootPath)
            ? Path.Combine(_env.ContentRootPath, "wwwroot")
            : _env.WebRootPath;

        var targetDir = Path.Combine(webRoot, "uploads", "couple-weddings");
        Directory.CreateDirectory(targetDir);

        var fileName = $"{DateTime.UtcNow:yyyyMMddHHmmss}_{Guid.NewGuid():N}{ext.ToLowerInvariant()}";
        var fullPath = Path.Combine(targetDir, fileName);

        await using (var stream = System.IO.File.Create(fullPath))
        {
            await file.CopyToAsync(stream);
        }

        var url = $"/uploads/couple-weddings/{fileName}";
        return Ok(new { success = true, url });
    }

    [HttpGet("api/wedding-invitation/{slug}")]
    [AllowAnonymous]
    public async Task<ActionResult<PublicWeddingInvitationDto>> GetPublicInvitation(string slug)
    {
        var viewerId = TryGetCurrentUserId();
        var data = await _service.GetPublicInvitationAsync(slug, viewerId);
        if (data == null)
            return NotFound(new { message = "Thiệp cưới không tồn tại hoặc chưa được xuất bản." });

        return Ok(data);
    }

    [HttpPost("api/wedding-invitation/{slug}/rsvp")]
    [AllowAnonymous]
    public async Task<IActionResult> SubmitRsvp(string slug, [FromBody] SubmitWeddingRsvpRequest request)
    {
        var (success, message, data) = await _service.SubmitPublicRsvpAsync(slug, request);
        if (!success) return BadRequest(new { success = false, message });
        return Ok(new { success = true, message, data });
    }

    [HttpPost("api/wedding-invitation/{slug}/wishes")]
    [AllowAnonymous]
    public async Task<IActionResult> SubmitWish(string slug, [FromBody] SubmitWeddingWishRequest request)
    {
        var (success, message, data) = await _service.SubmitPublicWishAsync(slug, request);
        if (!success) return BadRequest(new { success = false, message });
        return Ok(new { success = true, message, data });
    }

    // ==================== AUTHENTICATED COUPLE MANAGEMENT ====================

    [HttpGet("api/my-weddings")]
    [Authorize]
    public async Task<ActionResult<List<CoupleWeddingSummaryDto>>> GetMyWeddings()
    {
        var userId = TryGetCurrentUserId();
        if (!userId.HasValue) return Unauthorized();

        var items = await _service.GetMyWeddingsAsync(userId.Value);
        return Ok(items);
    }

    [HttpGet("api/my-weddings/{weddingId:long}")]
    [Authorize]
    public async Task<ActionResult<CoupleWeddingDetailDto>> GetMyWeddingById(long weddingId)
    {
        var userId = TryGetCurrentUserId();
        if (!userId.HasValue) return Unauthorized();

        var item = await _service.GetMyWeddingByIdAsync(userId.Value, weddingId);
        if (item == null) return NotFound(new { message = "Không tìm thấy trang thiệp cưới." });

        return Ok(item);
    }

    [HttpPost("api/my-weddings")]
    [Authorize]
    public async Task<IActionResult> CreateMyWedding([FromBody] CreateCoupleWeddingRequest request)
    {
        var userId = TryGetCurrentUserId();
        if (!userId.HasValue) return Unauthorized();

        var (success, message, data) = await _service.CreateMyWeddingAsync(userId.Value, request);
        if (!success) return BadRequest(new { success = false, message });

        return Ok(new { success = true, message, data });
    }

    [HttpPut("api/my-weddings/{weddingId:long}")]
    [Authorize]
    public async Task<IActionResult> UpdateMyWedding(long weddingId, [FromBody] UpdateCoupleWeddingRequest request)
    {
        var userId = TryGetCurrentUserId();
        if (!userId.HasValue) return Unauthorized();

        var (success, message, data) = await _service.UpdateMyWeddingAsync(userId.Value, weddingId, request);
        if (!success) return BadRequest(new { success = false, message });

        return Ok(new { success = true, message, data });
    }

    [HttpDelete("api/my-weddings/{weddingId:long}")]
    [Authorize]
    public async Task<IActionResult> DeleteMyWedding(long weddingId)
    {
        var userId = TryGetCurrentUserId();
        if (!userId.HasValue) return Unauthorized();

        var (success, message) = await _service.DeleteMyWeddingAsync(userId.Value, weddingId);
        if (!success) return NotFound(new { success = false, message });

        return Ok(new { success = true, message });
    }

    [HttpGet("api/my-weddings/{weddingId:long}/guests")]
    [Authorize]
    public async Task<ActionResult<CoupleWeddingGuestsDashboardDto>> GetMyWeddingGuests(long weddingId)
    {
        var userId = TryGetCurrentUserId();
        if (!userId.HasValue) return Unauthorized();

        var data = await _service.GetMyWeddingGuestsAsync(userId.Value, weddingId);
        if (data == null) return NotFound(new { message = "Không tìm thấy trang thiệp cưới." });

        return Ok(data);
    }

    [HttpPatch("api/my-weddings/{weddingId:long}/wishes/{wishId:long}/visibility")]
    [Authorize]
    public async Task<IActionResult> ToggleWishVisibility(
        long weddingId,
        long wishId,
        [FromBody] ToggleWishVisibilityRequest request)
    {
        var userId = TryGetCurrentUserId();
        if (!userId.HasValue) return Unauthorized();

        var (success, message) = await _service.ToggleWishVisibilityAsync(userId.Value, weddingId, wishId, request.IsVisible);
        if (!success) return NotFound(new { success = false, message });

        return Ok(new { success = true, message });
    }

    [HttpDelete("api/my-weddings/{weddingId:long}/rsvps/{rsvpId:long}")]
    [Authorize]
    public async Task<IActionResult> DeleteRsvp(long weddingId, long rsvpId)
    {
        var userId = TryGetCurrentUserId();
        if (!userId.HasValue) return Unauthorized();

        var (success, message) = await _service.DeleteRsvpAsync(userId.Value, weddingId, rsvpId);
        if (!success) return NotFound(new { success = false, message });

        return Ok(new { success = true, message });
    }

    private Guid? TryGetCurrentUserId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(raw, out var id) ? id : null;
    }
}
