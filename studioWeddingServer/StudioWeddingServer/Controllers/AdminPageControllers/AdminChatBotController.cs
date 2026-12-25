using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudioWeddingServer.DTOs.AdminPageDTOs;
using StudioWeddingServer.Models;
using StudioWeddingServer.Services.AdminPageServices.AdminChatBotServices;
using StudioWeddingServer.Tools.AdminPage;

namespace StudioWeddingServer.Controllers.AdminPageControllers;

[ApiController]
[Route("api/admin/chatbot")]
[Authorize(Roles = "ADMIN,STAFF,Admin,Staff")]
public class AdminChatBotController : ControllerBase
{
    private readonly IAdminChatBotService _adminChatBotService;
    private readonly StudioWeddingDbContext _context;

    public AdminChatBotController(
        IAdminChatBotService adminChatBotService,
        StudioWeddingDbContext context)
    {
        _adminChatBotService = adminChatBotService;
        _context = context;
    }

    /// <summary>
    /// Lấy cấu hình Trợ lý Quản trị từ Configurations/AdminPage/chatbot-admin.yml
    /// </summary>
    [HttpGet("config")]
    public ActionResult<AdminChatBotConfigResponse> GetConfig()
    {
        return Ok(_adminChatBotService.GetConfig());
    }

    /// <summary>
    /// Gửi lệnh / câu hỏi tới Trợ lý AI Quản trị (có xác thực JWT & kiểm tra quyền RBAC trực tiếp trong DB)
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<AdminChatBotResponse>> Send([FromBody] AdminChatBotRequest request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Message))
            return BadRequest(new { message = "Message is required." });

        var (caller, authError) = await ResolveActiveAdminCallerAsync();
        if (authError != null || caller == null)
            return authError!;

        try
        {
            var response = await _adminChatBotService.SendMessageAsync(request, caller);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return StatusCode(502, new
            {
                message = "Không thể kết nối tới Gemini AI cho cổng quản trị. Vui lòng kiểm tra lại API Key hoặc Model.",
                detail = ex.Message
            });
        }
    }

    private async Task<(AdminChatBotCallerContext? caller, ActionResult? error)> ResolveActiveAdminCallerAsync()
    {
        var rawId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(rawId, out var callerId))
        {
            return (null, Unauthorized(new { message = "Phiên đăng nhập quản trị không hợp lệ." }));
        }

        var user = await _context.Users
            .AsNoTracking()
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                    .ThenInclude(r => r.RolePermissions)
                        .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(u => u.UserId == callerId);

        if (user == null || !user.IsActive)
        {
            return (null, Unauthorized(new { message = "Tài khoản quản trị hiện không khả dụng." }));
        }

        var roles = user.UserRoles
            .Where(ur => ur.Role != null)
            .Select(ur => ur.Role.Name.Trim().ToUpperInvariant())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        if (!roles.Contains("ADMIN") && !roles.Contains("STAFF"))
        {
            return (null, StatusCode(StatusCodes.Status403Forbidden, new
            {
                message = "Chỉ tài khoản Quản trị viên (ADMIN) hoặc Nhân viên (STAFF) mới được sử dụng Trợ lý Quản trị."
            }));
        }

        var permissions = user.UserRoles
            .Where(ur => ur.Role != null)
            .SelectMany(ur => ur.Role.RolePermissions)
            .Where(rp => rp.Permission != null)
            .Select(rp => rp.Permission.Name.Trim().ToUpperInvariant())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var displayName = string.IsNullOrWhiteSpace(user.FullName) ? user.Username : user.FullName;

        return (new AdminChatBotCallerContext(user.UserId, displayName, roles, permissions), null);
    }
}
