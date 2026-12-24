using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudioWeddingServer.DTOs.UserPageDTOs.BookingDTOs;
using StudioWeddingServer.Services.UserPageServices.BookingServices;

namespace StudioWeddingServer.Controllers.UserPageControllers;

[ApiController]
[Route("api/[controller]")]
public class BookingController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public BookingController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    private Guid? GetCurrentUserId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(raw, out var userId) ? userId : null;
    }

    [HttpGet("availability")]
    public async Task<ActionResult<MonthAvailabilityResponse>> GetAvailability([FromQuery] int year, [FromQuery] int month)
    {
        var result = await _bookingService.GetMonthAvailabilityAsync(year, month);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<BookingActionResponse>> CreateBooking([FromBody] CreateBookingRequest request)
    {
        var userId = GetCurrentUserId();
        var result = await _bookingService.CreateBookingAsync(userId, request);
        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    [Authorize]
    [HttpGet("my-bookings")]
    public async Task<ActionResult<BookingListResponse>> GetMyBookings(
        [FromQuery] string? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized(new BookingListResponse { Success = false, Message = "Phiên đăng nhập không hợp lệ." });
        }

        var result = await _bookingService.GetMyBookingsAsync(userId.Value, status, page, pageSize);
        return Ok(result);
    }

    [HttpGet("lookup")]
    public async Task<ActionResult<BookingActionResponse>> LookupBooking(
        [FromQuery] string bookingCode,
        [FromQuery] string phone)
    {
        var result = await _bookingService.LookupBookingAsync(bookingCode, phone);
        if (!result.Success)
        {
            return NotFound(result);
        }

        return Ok(result);
    }

    [Authorize]
    [HttpGet("{bookingCode}")]
    public async Task<ActionResult<BookingActionResponse>> GetBookingDetail(string bookingCode)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized(new BookingActionResponse { Success = false, Message = "Phiên đăng nhập không hợp lệ." });
        }

        var result = await _bookingService.GetBookingDetailAsync(userId.Value, bookingCode);
        if (!result.Success)
        {
            return NotFound(result);
        }

        return Ok(result);
    }

    [Authorize]
    [HttpPut("{bookingId:long}/cancel")]
    public async Task<ActionResult<BookingActionResponse>> CancelBooking(long bookingId, [FromBody] CancelBookingRequest? request)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized(new BookingActionResponse { Success = false, Message = "Phiên đăng nhập không hợp lệ." });
        }

        var result = await _bookingService.CancelBookingAsync(userId.Value, bookingId, request?.Reason);
        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }
}
