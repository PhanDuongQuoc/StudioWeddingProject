using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudioWeddingServer.DTOs.AdminPageDTOs;
using StudioWeddingServer.DTOs.UserPageDTOs.BookingDTOs;
using StudioWeddingServer.Services.AdminPageServices.AdminBookingServices;

namespace StudioWeddingServer.Controllers.AdminPageControllers;

[ApiController]
[Route("api/admin/booking")]
[Authorize(Roles = "ADMIN,STAFF,Admin,Staff")]
public class AdminBookingController : ControllerBase
{
    private readonly IAdminBookingService _bookingService;

    public AdminBookingController(IAdminBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedAdminResponse<BookingDetailDto>>> GetBookings(
        [FromQuery] string? search = null,
        [FromQuery] string? status = null,
        [FromQuery] DateOnly? eventFrom = null,
        [FromQuery] DateOnly? eventTo = null,
        [FromQuery] string? sortBy = "createdAt",
        [FromQuery] string? sortDir = "desc",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12)
    {
        var result = await _bookingService.GetBookingsAsync(search, status, eventFrom, eventTo, sortBy, sortDir, page, pageSize);
        return Ok(result);
    }

    [HttpGet("{bookingId:long}")]
    public async Task<ActionResult<BookingActionResponse>> GetById(long bookingId)
    {
        var detail = await _bookingService.GetByIdAsync(bookingId);
        return Ok(new BookingActionResponse
        {
            Success = true,
            Message = "Thành công.",
            Booking = detail
        });
    }

    [HttpPut("{bookingId:long}/status")]
    public async Task<ActionResult<BookingActionResponse>> UpdateStatus(long bookingId, [FromBody] UpdateBookingStatusRequest request)
    {
        var detail = await _bookingService.UpdateStatusAsync(bookingId, request);
        return Ok(new BookingActionResponse
        {
            Success = true,
            Message = "Cập nhật trạng thái đơn đặt lịch thành công!",
            Booking = detail
        });
    }

    [HttpPut("{bookingId:long}/adjustment")]
    public async Task<ActionResult<BookingActionResponse>> AdjustBooking(long bookingId, [FromBody] UpdateBookingAdjustmentRequest request)
    {
        var detail = await _bookingService.AdjustBookingAsync(bookingId, request);
        return Ok(new BookingActionResponse
        {
            Success = true,
            Message = "Cập nhật thông tin đơn hàng thành công!",
            Booking = detail
        });
    }
}
