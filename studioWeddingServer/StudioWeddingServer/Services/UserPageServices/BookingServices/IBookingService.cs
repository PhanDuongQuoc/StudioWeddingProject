using StudioWeddingServer.DTOs.UserPageDTOs.BookingDTOs;

namespace StudioWeddingServer.Services.UserPageServices.BookingServices;

public interface IBookingService
{
    Task<MonthAvailabilityResponse> GetMonthAvailabilityAsync(int year, int month);
    Task<BookingActionResponse> CreateBookingAsync(Guid? userId, CreateBookingRequest request);
    Task<BookingListResponse> GetMyBookingsAsync(Guid userId, string? status, int page = 1, int pageSize = 10);
    Task<BookingActionResponse> GetBookingDetailAsync(Guid userId, string bookingCode);
    Task<BookingActionResponse> LookupBookingAsync(string bookingCode, string phone);
    Task<BookingActionResponse> CancelBookingAsync(Guid userId, long bookingId, string? reason);
}
