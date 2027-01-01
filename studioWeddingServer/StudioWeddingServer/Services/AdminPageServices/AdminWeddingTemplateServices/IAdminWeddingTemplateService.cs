using StudioWeddingServer.DTOs.AdminPageDTOs;

namespace StudioWeddingServer.Services.AdminPageServices.AdminWeddingTemplateServices;

public interface IAdminWeddingTemplateService
{
    Task<PagedAdminResponse<AdminWeddingTemplateRowDto>> GetTemplatesAsync(
        string? search, string? status, int page, int pageSize);
    Task<long> CreateTemplateAsync(UpsertAdminWeddingTemplateRequest request, Guid? actorUserId);
    Task UpdateTemplateAsync(long templateId, UpsertAdminWeddingTemplateRequest request, Guid? actorUserId);
    Task DeleteTemplateAsync(long templateId);

    Task<PagedAdminResponse<AdminCoupleWeddingRowDto>> GetCoupleWeddingsAsync(
        string? search, string? status, int page, int pageSize);
    Task UpdateCoupleWeddingStatusAsync(long weddingId, UpdateCoupleWeddingStatusRequest request);
    Task DeleteCoupleWeddingAsync(long weddingId);
}
