using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudioWeddingServer.DTOs.AdminPageDTOs;
using StudioWeddingServer.Exceptions;
using StudioWeddingServer.Services.AdminPageServices.AdminAuthServices;
using StudioWeddingServer.Services.AdminPageServices.AdminChatBotServices;

namespace StudioWeddingServer.Controllers.AdminPageControllers;

[ApiController]
[Route("api/admin/chatbot")]
[Authorize(Roles = "ADMIN,STAFF,Admin,Staff")]
public class AdminChatBotController : ControllerBase
{
    private readonly IAdminChatBotService _adminChatBotService;
    private readonly IAdminAuthService _adminAuthService;

    public AdminChatBotController(
        IAdminChatBotService adminChatBotService,
        IAdminAuthService adminAuthService)
    {
        _adminChatBotService = adminChatBotService;
        _adminAuthService = adminAuthService;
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
        var rawId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(rawId, out var callerId))
            throw new UnauthorizedException("Phiên đăng nhập quản trị không hợp lệ.");

        var caller = await _adminAuthService.ResolveChatBotCallerAsync(callerId);

        try
        {
            var response = await _adminChatBotService.SendMessageAsync(request, caller);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return StatusCode(502, new
            {
                success = false,
                message = "Không thể kết nối tới Gemini AI cho cổng quản trị. Vui lòng kiểm tra lại API Key hoặc Model.",
                detail = ex.Message
            });
        }
    }
}
