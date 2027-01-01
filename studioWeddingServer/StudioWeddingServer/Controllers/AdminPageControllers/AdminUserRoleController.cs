using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudioWeddingServer.DTOs.AdminPageDTOs;
using StudioWeddingServer.Exceptions;
using StudioWeddingServer.Services.AdminPageServices.AdminUserRoleServices;

namespace StudioWeddingServer.Controllers.AdminPageControllers;

[ApiController]
[Route("api/admin/rbac")]
[Authorize(Roles = "ADMIN,Admin")]
public class AdminUserRoleController : ControllerBase
{
    private readonly IAdminUserRoleService _userRoleService;

    public AdminUserRoleController(IAdminUserRoleService userRoleService)
    {
        _userRoleService = userRoleService;
    }

    // ==================== USERS & ROLES ASSIGNMENT ====================

    [HttpGet("users")]
    public async Task<ActionResult<PagedAdminResponse<AdminAccountRowDto>>> GetUsers(
        [FromQuery] string? search = null,
        [FromQuery] string? role = "ALL",
        [FromQuery] string? status = "ALL",
        [FromQuery] string? sortBy = "createdAt",
        [FromQuery] string? sortDir = "desc",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _userRoleService.GetUsersAsync(
            RequireCurrentUserId(), search, role, status, sortBy, sortDir, page, pageSize);
        return Ok(result);
    }

    [HttpPost("users")]
    public async Task<ActionResult<object>> CreateAccount([FromBody] CreateAdminAccountRequest request)
    {
        var (userId, username) = await _userRoleService.CreateAccountAsync(RequireCurrentUserId(), request);
        return Ok(new { success = true, message = $"Đã tạo tài khoản {username} thành công.", userId });
    }

    [HttpPut("users/{userId:guid}/roles")]
    public async Task<ActionResult<object>> UpdateAccountRoles(Guid userId, [FromBody] UpdateAccountRolesRequest request)
    {
        var username = await _userRoleService.UpdateAccountRolesAsync(RequireCurrentUserId(), userId, request);
        return Ok(new { success = true, message = $"Đã cập nhật vai trò cho tài khoản {username}." });
    }

    [HttpPut("users/{userId:guid}/status")]
    public async Task<ActionResult<object>> UpdateAccountStatus(Guid userId, [FromBody] UpdateAccountStatusRequest request)
    {
        var message = await _userRoleService.UpdateAccountStatusAsync(RequireCurrentUserId(), userId, request);
        return Ok(new { success = true, message });
    }

    [HttpPut("users/{userId:guid}/password")]
    public async Task<ActionResult<object>> ResetAccountPassword(Guid userId, [FromBody] ResetAccountPasswordRequest request)
    {
        var username = await _userRoleService.ResetAccountPasswordAsync(RequireCurrentUserId(), userId, request);
        return Ok(new { success = true, message = $"Đã đặt lại mật khẩu cho tài khoản {username}." });
    }

    // ==================== ROLES & PERMISSIONS MATRIX ====================

    [HttpGet("roles")]
    public async Task<ActionResult<object>> GetRolesAndPermissions()
    {
        var (roles, permissions) = await _userRoleService.GetRolesAndPermissionsAsync(RequireCurrentUserId());
        return Ok(new
        {
            success = true,
            message = "Thành công.",
            roles,
            permissions
        });
    }

    [HttpPut("roles/{roleId:long}/permissions")]
    public async Task<ActionResult<object>> UpdateRolePermissions(long roleId, [FromBody] UpdateRolePermissionsRequest request)
    {
        var (roleName, count) = await _userRoleService.UpdateRolePermissionsAsync(RequireCurrentUserId(), roleId, request);
        return Ok(new
        {
            success = true,
            message = $"Đã lưu {count} quyền cho vai trò {roleName}."
        });
    }

    private Guid RequireCurrentUserId()
    {
        var rawId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(rawId, out var userId))
            throw new UnauthorizedException("Phiên đăng nhập không hợp lệ.");

        return userId;
    }
}
