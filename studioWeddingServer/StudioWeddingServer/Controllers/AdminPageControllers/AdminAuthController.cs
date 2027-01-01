using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudioWeddingServer.DTOs.AdminPageDTOs;
using StudioWeddingServer.Exceptions;
using StudioWeddingServer.Services.AdminPageServices.AdminAuthServices;

namespace StudioWeddingServer.Controllers.AdminPageControllers;

[ApiController]
[Route("api/admin/auth")]
public class AdminAuthController : ControllerBase
{
    private readonly IAdminAuthService _adminAuthService;

    public AdminAuthController(IAdminAuthService adminAuthService)
    {
        _adminAuthService = adminAuthService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<AdminLoginResponse>> Login([FromBody] AdminLoginRequest request)
    {
        var response = await _adminAuthService.LoginAsync(request);
        return Ok(response);
    }

    [Authorize(Roles = "ADMIN,STAFF,Admin,Staff")]
    [HttpGet("me")]
    public async Task<ActionResult<AdminMeResponse>> GetMe()
    {
        var rawId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(rawId, out var userId))
            throw new UnauthorizedException("Phiên đăng nhập không hợp lệ.");

        var response = await _adminAuthService.GetMeAsync(userId);
        return Ok(response);
    }
}
