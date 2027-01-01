using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudioWeddingServer.DTOs.AdminPageDTOs;
using StudioWeddingServer.Services.AdminPageServices.AdminWeddingTemplateServices;

namespace StudioWeddingServer.Controllers.AdminPageControllers;

[ApiController]
[Route("api/admin/wedding-templates")]
[Authorize(Roles = "ADMIN,STAFF,Admin,Staff")]
public class AdminWeddingTemplateController : ControllerBase
{
    private readonly IAdminWeddingTemplateService _templateService;

    public AdminWeddingTemplateController(IAdminWeddingTemplateService templateService)
    {
        _templateService = templateService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedAdminResponse<AdminWeddingTemplateRowDto>>> GetTemplates(
        [FromQuery] string? search = null,
        [FromQuery] string? status = "ALL",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _templateService.GetTemplatesAsync(search, status, page, pageSize);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateTemplate([FromBody] UpsertAdminWeddingTemplateRequest request)
    {
        var templateId = await _templateService.CreateTemplateAsync(request, TryGetCurrentUserId());
        return Ok(new { success = true, message = "Đã tạo mẫu thiệp cưới mới.", templateId });
    }

    [HttpPut("{templateId:long}")]
    public async Task<IActionResult> UpdateTemplate(long templateId, [FromBody] UpsertAdminWeddingTemplateRequest request)
    {
        await _templateService.UpdateTemplateAsync(templateId, request, TryGetCurrentUserId());
        return Ok(new { success = true, message = "Đã cập nhật mẫu thiệp cưới." });
    }

    [HttpDelete("{templateId:long}")]
    public async Task<IActionResult> DeleteTemplate(long templateId)
    {
        await _templateService.DeleteTemplateAsync(templateId);
        return Ok(new { success = true, message = "Đã xóa mẫu thiệp cưới." });
    }

    [HttpGet("couple-weddings")]
    public async Task<ActionResult<PagedAdminResponse<AdminCoupleWeddingRowDto>>> GetCoupleWeddings(
        [FromQuery] string? search = null,
        [FromQuery] string? status = "ALL",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _templateService.GetCoupleWeddingsAsync(search, status, page, pageSize);
        return Ok(result);
    }

    [HttpPatch("couple-weddings/{weddingId:long}/status")]
    public async Task<IActionResult> UpdateCoupleWeddingStatus(
        long weddingId,
        [FromBody] UpdateCoupleWeddingStatusRequest request)
    {
        await _templateService.UpdateCoupleWeddingStatusAsync(weddingId, request);
        return Ok(new { success = true, message = "Đã cập nhật trạng thái trang cưới." });
    }

    [HttpDelete("couple-weddings/{weddingId:long}")]
    public async Task<IActionResult> DeleteCoupleWedding(long weddingId)
    {
        await _templateService.DeleteCoupleWeddingAsync(weddingId);
        return Ok(new { success = true, message = "Đã xóa trang thiệp cưới." });
    }

    private Guid? TryGetCurrentUserId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(raw, out var id) ? id : null;
    }
}
