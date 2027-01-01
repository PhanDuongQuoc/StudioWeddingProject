using StudioWeddingServer.DTOs.AdminPageDTOs;

namespace StudioWeddingServer.Services.AdminPageServices.AdminCatalogServices;

public interface IAdminCatalogService
{
    Task<PagedAdminResponse<AdminServiceDto>> GetServicesAsync(
        string? search, string? status, string? sortBy, string? sortDir, int page, int pageSize);
    Task<List<object>> GetAllServicesForSelectAsync();
    Task<long> CreateServiceAsync(UpsertServiceRequest request, Guid? actorUserId);
    Task UpdateServiceAsync(long serviceId, UpsertServiceRequest request, Guid? actorUserId);
    Task DeleteServiceAsync(long serviceId);

    Task<PagedAdminResponse<AdminPackageDto>> GetPackagesAsync(
        string? search, string? status, string? sortBy, string? sortDir, int page, int pageSize);
    Task<long> CreatePackageAsync(UpsertPackageRequest request, Guid? actorUserId);
    Task UpdatePackageAsync(long packageId, UpsertPackageRequest request, Guid? actorUserId);
    Task DeletePackageAsync(long packageId);
}
