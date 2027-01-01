using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudioWeddingServer.DTOs.AdminPageDTOs;
using StudioWeddingServer.Services.AdminPageServices.AdminCustomerContactServices;

namespace StudioWeddingServer.Controllers.AdminPageControllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "ADMIN,STAFF,Admin,Staff")]
public class AdminCustomerContactController : ControllerBase
{
    private readonly IAdminCustomerContactService _customerContactService;

    public AdminCustomerContactController(IAdminCustomerContactService customerContactService)
    {
        _customerContactService = customerContactService;
    }

    [HttpGet("customer")]
    public async Task<ActionResult<PagedAdminResponse<AdminCustomerRowDto>>> GetCustomers(
        [FromQuery] string? search = null,
        [FromQuery] string? sortBy = "createdAt",
        [FromQuery] string? sortDir = "desc",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 15)
    {
        var result = await _customerContactService.GetCustomersAsync(search, sortBy, sortDir, page, pageSize);
        return Ok(result);
    }

    [HttpGet("contact-request")]
    public async Task<ActionResult<PagedAdminResponse<AdminContactRowDto>>> GetContactRequests(
        [FromQuery] string? status = "ALL",
        [FromQuery] string? search = null,
        [FromQuery] string? sortBy = "createdAt",
        [FromQuery] string? sortDir = "desc",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 15)
    {
        var result = await _customerContactService.GetContactRequestsAsync(status, search, sortBy, sortDir, page, pageSize);
        return Ok(result);
    }

    [HttpPut("contact-request/{contactRequestId:long}/status")]
    public async Task<IActionResult> UpdateContactStatus(long contactRequestId, [FromBody] UpdateContactStatusRequest request)
    {
        var rawUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        Guid? staffId = Guid.TryParse(rawUserId, out var parsed) ? parsed : null;

        await _customerContactService.UpdateContactStatusAsync(contactRequestId, request, staffId);
        return Ok(new { success = true, message = "Cập nhật trạng thái tư vấn thành công!" });
    }
}
