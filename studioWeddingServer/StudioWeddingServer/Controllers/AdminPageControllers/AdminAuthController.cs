using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudioWeddingServer.DTOs.AdminPageDTOs;
using StudioWeddingServer.Models;

namespace StudioWeddingServer.Controllers.AdminPageControllers;

[ApiController]
[Route("api/admin/auth")]
public class AdminAuthController : ControllerBase
{
    private readonly StudioWeddingDbContext _context;
    private readonly JwtService _jwtService;

    public AdminAuthController(StudioWeddingDbContext context, JwtService jwtService)
    {
        _context = context;
        _jwtService = jwtService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<AdminLoginResponse>> Login([FromBody] AdminLoginRequest request)
    {
        var identifier = request.Identifier?.Trim().ToLower() ?? string.Empty;
        var password = request.Password ?? string.Empty;

        if (string.IsNullOrWhiteSpace(identifier) || string.IsNullOrWhiteSpace(password))
        {
            return BadRequest(new AdminLoginResponse
            {
                Success = false,
                Message = "Vui lòng nhập đầy đủ tài khoản và mật khẩu."
            });
        }

        var user = await _context.Users
            .AsNoTracking()
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                    .ThenInclude(r => r.RolePermissions)
                        .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(u => u.Email.ToLower() == identifier || u.Username.ToLower() == identifier);

        if (user == null)
        {
            return Unauthorized(new AdminLoginResponse
            {
                Success = false,
                Message = "Tài khoản quản trị không tồn tại."
            });
        }

        if (!user.IsActive)
        {
            return Unauthorized(new AdminLoginResponse
            {
                Success = false,
                Message = "Tài khoản của bạn đã bị khóa."
            });
        }

        bool verified;
        try
        {
            verified = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
        }
        catch
        {
            verified = false;
        }

        if (!verified)
        {
            return Unauthorized(new AdminLoginResponse
            {
                Success = false,
                Message = "Mật khẩu không chính xác."
            });
        }

        var roles = user.UserRoles
            .Where(ur => ur.Role != null)
            .Select(ur => ur.Role.Name.ToUpper())
            .Distinct()
            .ToList();

        bool isAdminOrStaff = roles.Any(r => r == "ADMIN" || r == "STAFF");
        if (!isAdminOrStaff)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new AdminLoginResponse
            {
                Success = false,
                Message = "Tài khoản khách hàng không có quyền truy cập trang Quản trị."
            });
        }

        var permissions = user.UserRoles
            .Where(ur => ur.Role != null)
            .SelectMany(ur => ur.Role.RolePermissions)
            .Where(rp => rp.Permission != null)
            .Select(rp => rp.Permission.Name.ToUpper())
            .Distinct()
            .ToList();

        var token = _jwtService.GenerateToken(user.UserId, user.Email, roles);

        return Ok(new AdminLoginResponse
        {
            Success = true,
            Message = "Đăng nhập quản trị thành công!",
            AccessToken = token,
            TokenType = "Bearer",
            User = new AdminUserInfoDto
            {
                UserId = user.UserId,
                Username = user.Username,
                Email = user.Email,
                FullName = user.FullName ?? user.Username,
                Phone = user.Phone
            },
            Roles = roles,
            Permissions = permissions
        });
    }

    [Authorize(Roles = "ADMIN,STAFF,Admin,Staff")]
    [HttpGet("me")]
    public async Task<ActionResult<AdminMeResponse>> GetMe()
    {
        var rawId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(rawId, out var userId))
        {
            return Unauthorized(new AdminMeResponse { Success = false, Message = "Phiên đăng nhập không hợp lệ." });
        }

        var user = await _context.Users
            .AsNoTracking()
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                    .ThenInclude(r => r.RolePermissions)
                        .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(u => u.UserId == userId);

        if (user == null || !user.IsActive)
        {
            return Unauthorized(new AdminMeResponse { Success = false, Message = "Tài khoản không khả dụng." });
        }

        var roles = user.UserRoles
            .Where(ur => ur.Role != null)
            .Select(ur => ur.Role.Name.ToUpper())
            .Distinct()
            .ToList();

        if (!roles.Any(r => r == "ADMIN" || r == "STAFF"))
        {
            return StatusCode(StatusCodes.Status403Forbidden, new AdminMeResponse
            {
                Success = false,
                Message = "Tài khoản không còn quyền truy cập cổng quản trị."
            });
        }

        var permissions = user.UserRoles
            .Where(ur => ur.Role != null)
            .SelectMany(ur => ur.Role.RolePermissions)
            .Where(rp => rp.Permission != null)
            .Select(rp => rp.Permission.Name.ToUpper())
            .Distinct()
            .ToList();

        var pendingBookings = await _context.Bookings.AsNoTracking().CountAsync(b => b.Status == "PENDING");
        var pendingPayments = await _context.Payments.AsNoTracking().CountAsync(p => p.PaymentStatus == "PENDING");
        var pendingReviews = await _context.Reviews.AsNoTracking().CountAsync(r => !r.IsApproved);
        var newContacts = await _context.ContactRequests.AsNoTracking().CountAsync(c => c.Status == "NEW");

        return Ok(new AdminMeResponse
        {
            Success = true,
            Message = "Thành công.",
            User = new AdminUserInfoDto
            {
                UserId = user.UserId,
                Username = user.Username,
                Email = user.Email,
                FullName = user.FullName ?? user.Username,
                Phone = user.Phone
            },
            Roles = roles,
            Permissions = permissions,
            Badges = new AdminBadgeSummaryDto
            {
                PendingBookings = pendingBookings,
                PendingPayments = pendingPayments,
                PendingReviews = pendingReviews,
                NewContacts = newContacts
            }
        });
    }
}
