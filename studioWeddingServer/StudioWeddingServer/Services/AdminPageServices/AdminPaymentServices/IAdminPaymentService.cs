using StudioWeddingServer.DTOs.AdminPageDTOs;

namespace StudioWeddingServer.Services.AdminPageServices.AdminPaymentServices;

public interface IAdminPaymentService
{
    Task<PagedAdminResponse<AdminPaymentRowDto>> GetPaymentsAsync(
        string? search, string? status, string? method,
        string? sortBy, string? sortDir, int page, int pageSize);
    Task RecordPaymentAsync(AdminRecordPaymentRequest request);
    Task UpdateStatusAsync(long paymentId, UpdatePaymentStatusRequest request);
}
