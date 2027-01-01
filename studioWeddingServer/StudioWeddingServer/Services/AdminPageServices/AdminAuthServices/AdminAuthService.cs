using Microsoft.EntityFrameworkCore;
using StudioWeddingServer.DTOs.AdminPageDTOs;
using StudioWeddingServer.Exceptions;
using StudioWeddingServer.Models;
using StudioWeddingServer.Tools.AdminPage;

namespace StudioWeddingServer.Services.AdminPageServices.AdminAuthServices;

public class AdminAuthService : IAdminAuthService
{
    private readonly StudioWeddingDbContext _context;
    private readonly JwtService _jwtService;

    public AdminAuthService(StudioWeddingDbContext context, JwtService jwtService)
    {
        _context = context;
        _jwtService = jwtService;
    }

    public async Task<AdminLoginResponse> LoginAsync(AdminLoginRequest request)
    {
        var identifier = request.Identifier?.Trim().ToLower() ?? string.Empty;
        var password = request.Password ?? string.Empty;

        var user = await _context.Users
            .AsNoTracking()
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                    .ThenInclude(r => r.RolePermissions)
                        .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(u => u.Email.ToLower() == identifier || u.Username.ToLower() == identifier)
            ?? throw new UnauthorizedException("Tài khoản quản trị không tồn tại.");

        if (!user.IsActive)
            throw new UnauthorizedException("Tài khoản của bạn đã bị khóa.");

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
            throw new UnauthorizedException("Mật khẩu không chính xác.");

        var roles = user.UserRoles
            .Where(ur => ur.Role != null)
            .Select(ur => ur.Role.Name.ToUpper())
            .Distinct()
            .ToList();

        if (!roles.Any(r => r is "ADMIN" or "STAFF"))
            throw new ForbiddenException("Tài khoản khách hàng không có quyền truy cập trang Quản trị.");

        var permissions = user.UserRoles
            .Where(ur => ur.Role != null)
            .SelectMany(ur => ur.Role.RolePermissions)
            .Where(rp => rp.Permission != null)
            .Select(rp => rp.Permission.Name.ToUpper())
            .Distinct()
            .ToList();

        var token = _jwtService.GenerateToken(user.UserId, user.Email, roles);

        return new AdminLoginResponse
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
        };
    }

    public async Task<AdminMeResponse> GetMeAsync(Guid userId)
    {
        var user = await _context.Users
            .AsNoTracking()
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                    .ThenInclude(r => r.RolePermissions)
                        .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(u => u.UserId == userId);

        if (user == null || !user.IsActive)
            throw new UnauthorizedException("Tài khoản không khả dụng.");

        var roles = user.UserRoles
            .Where(ur => ur.Role != null)
            .Select(ur => ur.Role.Name.ToUpper())
            .Distinct()
            .ToList();

        if (!roles.Any(r => r is "ADMIN" or "STAFF"))
            throw new ForbiddenException("Tài khoản không còn quyền truy cập cổng quản trị.");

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

        return new AdminMeResponse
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
        };
    }

    public async Task<AdminChatBotCallerContext> ResolveChatBotCallerAsync(Guid userId)
    {
        var user = await _context.Users
            .AsNoTracking()
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                    .ThenInclude(r => r.RolePermissions)
                        .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(u => u.UserId == userId);

        if (user == null || !user.IsActive)
            throw new UnauthorizedException("Tài khoản quản trị hiện không khả dụng.");

        var roles = user.UserRoles
            .Where(ur => ur.Role != null)
            .Select(ur => ur.Role.Name.Trim().ToUpperInvariant())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        if (!roles.Contains("ADMIN") && !roles.Contains("STAFF"))
            throw new ForbiddenException("Chỉ tài khoản Quản trị viên (ADMIN) hoặc Nhân viên (STAFF) mới được sử dụng Trợ lý Quản trị.");

        var permissions = user.UserRoles
            .Where(ur => ur.Role != null)
            .SelectMany(ur => ur.Role.RolePermissions)
            .Where(rp => rp.Permission != null)
            .Select(rp => rp.Permission.Name.Trim().ToUpperInvariant())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var displayName = string.IsNullOrWhiteSpace(user.FullName) ? user.Username : user.FullName;
        return new AdminChatBotCallerContext(user.UserId, displayName, roles, permissions);
    }
}
