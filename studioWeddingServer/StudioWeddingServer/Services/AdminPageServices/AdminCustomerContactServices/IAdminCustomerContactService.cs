using StudioWeddingServer.DTOs.AdminPageDTOs;

namespace StudioWeddingServer.Services.AdminPageServices.AdminCustomerContactServices;

public interface IAdminCustomerContactService
{
    Task<PagedAdminResponse<AdminCustomerRowDto>> GetCustomersAsync(
        string? search, string? sortBy, string? sortDir, int page, int pageSize);
    Task<PagedAdminResponse<AdminContactRowDto>> GetContactRequestsAsync(
        string? status, string? search, string? sortBy, string? sortDir, int page, int pageSize);
    Task UpdateContactStatusAsync(long contactRequestId, UpdateContactStatusRequest request, Guid? staffId);
}
