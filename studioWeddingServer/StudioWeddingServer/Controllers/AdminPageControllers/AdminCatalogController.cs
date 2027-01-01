using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudioWeddingServer.DTOs.AdminPageDTOs;
using StudioWeddingServer.Services.AdminPageServices.AdminCatalogServices;

namespace StudioWeddingServer.Controllers.AdminPageControllers;

[ApiController]
[Route("api/admin/catalog")]
[Authorize(Roles = "ADMIN,STAFF,Admin,Staff")]
public class AdminCatalogController : ControllerBase
{
    private readonly IAdminCatalogService _catalogService;

    public AdminCatalogController(IAdminCatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    // ==================== SERVICES ====================

    [HttpGet("services")]
    public async Task<ActionResult<PagedAdminResponse<AdminServiceDto>>> GetServices(
        [FromQuery] string? search = null,
        [FromQuery] string? status = "ALL",
        [FromQuery] string? sortBy = "createdAt",
        [FromQuery] string? sortDir = "desc",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _catalogService.GetServicesAsync(search, status, sortBy, sortDir, page, pageSize);
        return Ok(result);
    }

    [HttpGet("services/all")]
    public async Task<ActionResult<object>> GetAllServicesForSelect()
    {
        var items = await _catalogService.GetAllServicesForSelectAsync();
        return Ok(new { success = true, items });
    }

    [HttpPost("services")]
    public async Task<ActionResult<object>> CreateService([FromBody] UpsertServiceRequest request)
    {
        var serviceId = await _catalogService.CreateServiceAsync(request, TryGetCurrentUserId());
        return Ok(new { success = true, message = "Đã thêm dịch vụ mới.", serviceId });
    }

    [HttpPut("services/{serviceId:long}")]
    public async Task<ActionResult<object>> UpdateService(long serviceId, [FromBody] UpsertServiceRequest request)
    {
        await _catalogService.UpdateServiceAsync(serviceId, request, TryGetCurrentUserId());
        return Ok(new { success = true, message = "Đã cập nhật dịch vụ." });
    }

    [HttpDelete("services/{serviceId:long}")]
    public async Task<ActionResult<object>> DeleteService(long serviceId)
    {
        await _catalogService.DeleteServiceAsync(serviceId);
        return Ok(new { success = true, message = "Đã xóa dịch vụ." });
    }

    // ==================== PACKAGES ====================

    [HttpGet("packages")]
    public async Task<ActionResult<PagedAdminResponse<AdminPackageDto>>> GetPackages(
        [FromQuery] string? search = null,
        [FromQuery] string? status = "ALL",
        [FromQuery] string? sortBy = "createdAt",
        [FromQuery] string? sortDir = "desc",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _catalogService.GetPackagesAsync(search, status, sortBy, sortDir, page, pageSize);
        return Ok(result);
    }

    [HttpPost("packages")]
    public async Task<ActionResult<object>> CreatePackage([FromBody] UpsertPackageRequest request)
    {
        var packageId = await _catalogService.CreatePackageAsync(request, TryGetCurrentUserId());
        return Ok(new { success = true, message = "Đã tạo gói cưới mới.", packageId });
    }

    [HttpPut("packages/{packageId:long}")]
    public async Task<ActionResult<object>> UpdatePackage(long packageId, [FromBody] UpsertPackageRequest request)
    {
        await _catalogService.UpdatePackageAsync(packageId, request, TryGetCurrentUserId());
        return Ok(new { success = true, message = "Đã cập nhật gói cưới." });
    }

    [HttpDelete("packages/{packageId:long}")]
    public async Task<ActionResult<object>> DeletePackage(long packageId)
    {
        await _catalogService.DeletePackageAsync(packageId);
        return Ok(new { success = true, message = "Đã xóa gói cưới." });
    }

    private Guid? TryGetCurrentUserId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(raw, out var id) ? id : null;
    }
}
