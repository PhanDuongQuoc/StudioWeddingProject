using StudioWeddingServer.DTOs.AdminPageDTOs;

namespace StudioWeddingServer.Services.AdminPageServices.AdminUserRoleServices;

public interface IAdminUserRoleService
{
    Task<PagedAdminResponse<AdminAccountRowDto>> GetUsersAsync(
        Guid callerId, string? search, string? role, string? status,
        string? sortBy, string? sortDir, int page, int pageSize);
    Task<(Guid UserId, string Username)> CreateAccountAsync(Guid callerId, CreateAdminAccountRequest request);
    Task<string> UpdateAccountRolesAsync(Guid callerId, Guid targetUserId, UpdateAccountRolesRequest request);
    Task<string> UpdateAccountStatusAsync(Guid callerId, Guid targetUserId, UpdateAccountStatusRequest request);
    Task<string> ResetAccountPasswordAsync(Guid callerId, Guid targetUserId, ResetAccountPasswordRequest request);
    Task<(List<AdminRoleDetailDto> Roles, List<AdminPermissionItemDto> Permissions)> GetRolesAndPermissionsAsync(Guid callerId);
    Task<(string RoleName, int PermissionCount)> UpdateRolePermissionsAsync(Guid callerId, long roleId, UpdateRolePermissionsRequest request);
}
