using StudioWeddingServer.DTOs.AdminPageDTOs;
using StudioWeddingServer.DTOs.UserPageDTOs.BookingDTOs;

namespace StudioWeddingServer.Services.AdminPageServices.AdminBookingServices;

public interface IAdminBookingService
{
    Task<PagedAdminResponse<BookingDetailDto>> GetBookingsAsync(
        string? search, string? status, DateOnly? eventFrom, DateOnly? eventTo,
        string? sortBy, string? sortDir, int page, int pageSize);
    Task<BookingDetailDto> GetByIdAsync(long bookingId);
    Task<BookingDetailDto> UpdateStatusAsync(long bookingId, UpdateBookingStatusRequest request);
    Task<BookingDetailDto> AdjustBookingAsync(long bookingId, UpdateBookingAdjustmentRequest request);
}
