using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudioWeddingServer.DTOs.AdminPageDTOs;
using StudioWeddingServer.Services.AdminPageServices;

namespace StudioWeddingServer.Controllers.AdminPageControllers;

[ApiController]
[Route("api/admin/dashboard")]
[Authorize(Roles = "ADMIN,STAFF,Admin,Staff")]
public class AdminDashboardController : ControllerBase
{
    private readonly IAdminDashboardService _dashboardService;

    public AdminDashboardController(IAdminDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet("overview")]
    public async Task<ActionResult<AdminDashboardResponse>> GetOverview([FromQuery] int? year = null)
    {
        var result = await _dashboardService.GetOverviewAsync(year);
        return Ok(result);
    }

    [HttpGet("upcoming-events")]
    public async Task<ActionResult<PagedAdminResponse<UpcomingBookingRowDto>>> GetUpcomingEvents(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 6)
    {
        var result = await _dashboardService.GetUpcomingEventsPagedAsync(page, pageSize);
        return Ok(result);
    }

    [HttpGet("recent-bookings")]
    public async Task<ActionResult<PagedAdminResponse<UpcomingBookingRowDto>>> GetRecentBookings(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 6)
    {
        var result = await _dashboardService.GetRecentBookingsPagedAsync(page, pageSize);
        return Ok(result);
    }
}
