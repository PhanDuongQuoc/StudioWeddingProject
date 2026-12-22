using StudioWeddingServer.DTOs.UserPageDTOs.PaymentDTOs;

namespace StudioWeddingServer.Services.UserPageServices.PaymentServices;

public interface IPaymentService
{
    Task<PaymentSummaryResponse> GetBookingPaymentSummaryAsync(string bookingCode, Guid? userId, string? phone);
    Task<CreatePaymentResponse> CreatePaymentAsync(Guid? userId, CreatePaymentRequest request);
    Task<PaymentSummaryResponse> ConfirmDemoPaymentAsync(long paymentId, Guid? userId, string? phone);
}
