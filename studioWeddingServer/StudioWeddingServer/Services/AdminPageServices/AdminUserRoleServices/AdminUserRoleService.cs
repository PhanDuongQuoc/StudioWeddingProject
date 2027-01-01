using Microsoft.EntityFrameworkCore;
using StudioWeddingServer.DTOs.AdminPageDTOs;
using StudioWeddingServer.Exceptions;
using StudioWeddingServer.Models;

namespace StudioWeddingServer.Services.AdminPageServices.AdminUserRoleServices;

public class AdminUserRoleService : IAdminUserRoleService
{
    private readonly StudioWeddingDbContext _context;

    public AdminUserRoleService(StudioWeddingDbContext context)
    {
        _context = context;
    }

    public async Task<PagedAdminResponse<AdminAccountRowDto>> GetUsersAsync(
        Guid callerId, string? search, string? role, string? status,
        string? sortBy, string? sortDir, int page, int pageSize)
    {
        await EnsureActiveAdminCallerAsync(callerId);

        if (page < 1) page = 1;
        if (pageSize <= 0 || pageSize > 50) pageSize = 10;

        var query = _context.Users
            .AsNoTracking()
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(role) && !role.Equals("ALL", StringComparison.OrdinalIgnoreCase))
        {
            var roleUpper = role.Trim().ToUpperInvariant();
            query = query.Where(u => u.UserRoles.Any(ur => ur.Role.Name.ToUpper() == roleUpper));
        }

        if (!string.IsNullOrWhiteSpace(status) && !status.Equals("ALL", StringComparison.OrdinalIgnoreCase))
        {
            var st = status.Trim().ToUpperInvariant();
            if (st == "ACTIVE") query = query.Where(u => u.IsActive);
            else if (st == "LOCKED") query = query.Where(u => !u.IsActive);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(u =>
                u.Username.ToLower().Contains(term) ||
                u.Email.ToLower().Contains(term) ||
                (u.FullName != null && u.FullName.ToLower().Contains(term)) ||
                (u.Phone != null && u.Phone.ToLower().Contains(term)));
        }

        var totalItems = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

        bool asc = string.Equals(sortDir, "asc", StringComparison.OrdinalIgnoreCase);
        query = (sortBy?.Trim().ToLowerInvariant()) switch
        {
            "username" => asc ? query.OrderBy(u => u.Username) : query.OrderByDescending(u => u.Username),
            "fullname" => asc ? query.OrderBy(u => u.FullName) : query.OrderByDescending(u => u.FullName),
            "email" => asc ? query.OrderBy(u => u.Email) : query.OrderByDescending(u => u.Email),
            "isactive" => asc ? query.OrderBy(u => u.IsActive) : query.OrderByDescending(u => u.IsActive),
            _ => asc ? query.OrderBy(u => u.CreatedAt) : query.OrderByDescending(u => u.CreatedAt)
        };

        var rows = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return new PagedAdminResponse<AdminAccountRowDto>
        {
            Success = true,
            Message = "Thành công.",
            Items = rows.Select(u => new AdminAccountRowDto
            {
                UserId = u.UserId,
                Username = u.Username,
                Email = u.Email,
                FullName = u.FullName ?? u.Username,
                Phone = u.Phone,
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt,
                UpdatedAt = u.UpdatedAt,
                RoleIds = u.UserRoles.Select(ur => ur.RoleId).ToList(),
                RoleNames = u.UserRoles
                    .Where(ur => ur.Role != null)
                    .Select(ur => ur.Role.Name.ToUpper())
                    .Distinct()
                    .ToList(),
                IsCurrentUser = u.UserId == callerId
            }).ToList(),
            TotalItems = totalItems,
            Page = page,
            PageSize = pageSize,
            TotalPages = totalPages
        };
    }

    public async Task<(Guid UserId, string Username)> CreateAccountAsync(Guid callerId, CreateAdminAccountRequest request)
    {
        await EnsureActiveAdminCallerAsync(callerId);

        var username = request.Username.Trim();
        var email = request.Email.Trim().ToLowerInvariant();
        var roleIds = request.RoleIds.Distinct().ToList();

        if (await _context.Users.AnyAsync(u => u.Username.ToLower() == username.ToLower()))
            throw new ConflictException("Tên đăng nhập đã tồn tại trong hệ thống.");

        if (await _context.Users.AnyAsync(u => u.Email.ToLower() == email))
            throw new ConflictException("Email này đã được đăng ký cho tài khoản khác.");

        var validRoleIds = await _context.Roles
            .Where(r => roleIds.Contains(r.RoleId))
            .Select(r => r.RoleId)
            .ToListAsync();

        if (validRoleIds.Count == 0)
            throw new BadRequestException("Vai trò đã chọn không hợp lệ.");

        var now = DateTime.UtcNow;
        var user = new User
        {
            UserId = Guid.NewGuid(),
            Username = username,
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            FullName = string.IsNullOrWhiteSpace(request.FullName) ? username : request.FullName.Trim(),
            Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim(),
            IsActive = request.IsActive,
            CreatedAt = now,
            UpdatedAt = now
        };

        _context.Users.Add(user);

        foreach (var roleId in validRoleIds)
        {
            _context.UserRoles.Add(new UserRole
            {
                UserId = user.UserId,
                RoleId = roleId,
                AssignedAt = now
            });
        }

        await _context.SaveChangesAsync();
        return (user.UserId, user.Username);
    }

    public async Task<string> UpdateAccountRolesAsync(Guid callerId, Guid targetUserId, UpdateAccountRolesRequest request)
    {
        await EnsureActiveAdminCallerAsync(callerId);

        var target = await _context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.UserId == targetUserId)
            ?? throw new NotFoundException("Không tìm thấy tài khoản.");

        var newRoleIds = request.RoleIds.Distinct().ToList();
        var selectedRoles = await _context.Roles
            .Where(r => newRoleIds.Contains(r.RoleId))
            .ToListAsync();

        if (selectedRoles.Count == 0)
            throw new BadRequestException("Không tìm thấy vai trò hợp lệ.");

        bool targetWasAdmin = target.UserRoles.Any(ur => ur.Role != null && ur.Role.Name.Equals("ADMIN", StringComparison.OrdinalIgnoreCase));
        bool targetWillBeAdmin = selectedRoles.Any(r => r.Name.Equals("ADMIN", StringComparison.OrdinalIgnoreCase));

        if (target.UserId == callerId && !targetWillBeAdmin)
            throw new BadRequestException("Không thể tự gỡ vai trò ADMIN khỏi tài khoản đang đăng nhập.");

        if (targetWasAdmin && !targetWillBeAdmin)
        {
            var otherActiveAdmins = await CountOtherActiveAdminsAsync(target.UserId);
            if (otherActiveAdmins == 0)
                throw new BadRequestException("Không thể hạ quyền tài khoản ADMIN hoạt động cuối cùng trong hệ thống.");
        }

        _context.UserRoles.RemoveRange(target.UserRoles);

        var now = DateTime.UtcNow;
        foreach (var r in selectedRoles)
        {
            _context.UserRoles.Add(new UserRole
            {
                UserId = target.UserId,
                RoleId = r.RoleId,
                AssignedAt = now
            });
        }

        target.UpdatedAt = now;
        await _context.SaveChangesAsync();
        return target.Username;
    }

    public async Task<string> UpdateAccountStatusAsync(Guid callerId, Guid targetUserId, UpdateAccountStatusRequest request)
    {
        await EnsureActiveAdminCallerAsync(callerId);

        var target = await _context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.UserId == targetUserId)
            ?? throw new NotFoundException("Không tìm thấy tài khoản.");

        if (!request.IsActive)
        {
            if (target.UserId == callerId)
                throw new BadRequestException("Không thể tự khóa tài khoản đang đăng nhập.");

            bool isTargetAdmin = target.UserRoles.Any(ur => ur.Role != null && ur.Role.Name.Equals("ADMIN", StringComparison.OrdinalIgnoreCase));
            if (isTargetAdmin && await CountOtherActiveAdminsAsync(target.UserId) == 0)
                throw new BadRequestException("Không thể khóa tài khoản ADMIN hoạt động cuối cùng trong hệ thống.");
        }

        target.IsActive = request.IsActive;
        target.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return request.IsActive
            ? $"Đã mở khóa tài khoản {target.Username}."
            : $"Đã khóa tài khoản {target.Username}.";
    }

    public async Task<string> ResetAccountPasswordAsync(Guid callerId, Guid targetUserId, ResetAccountPasswordRequest request)
    {
        await EnsureActiveAdminCallerAsync(callerId);

        var target = await _context.Users.FirstOrDefaultAsync(u => u.UserId == targetUserId)
            ?? throw new NotFoundException("Không tìm thấy tài khoản.");

        target.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        target.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return target.Username;
    }

    public async Task<(List<AdminRoleDetailDto> Roles, List<AdminPermissionItemDto> Permissions)> GetRolesAndPermissionsAsync(Guid callerId)
    {
        await EnsureActiveAdminCallerAsync(callerId);

        var roles = await _context.Roles
            .AsNoTracking()
            .Include(r => r.UserRoles)
            .Include(r => r.RolePermissions)
            .OrderBy(r => r.RoleId)
            .ToListAsync();

        var permissions = await _context.Permissions
            .AsNoTracking()
            .OrderBy(p => p.Name)
            .ToListAsync();

        var roleDtos = roles.Select(r =>
        {
            var upper = r.Name.ToUpper();
            bool isSystem = upper is "ADMIN" or "STAFF" or "CUSTOMER";
            bool canEditPerms = upper != "ADMIN" && upper != "CUSTOMER";

            return new AdminRoleDetailDto
            {
                RoleId = r.RoleId,
                Name = upper,
                Description = r.Description,
                IsSystemRole = isSystem,
                CanEditPermissions = canEditPerms,
                UserCount = r.UserRoles.Count,
                PermissionIds = r.RolePermissions.Select(rp => rp.PermissionId).ToList(),
                CreatedAt = r.CreatedAt
            };
        }).ToList();

        var permDtos = permissions.Select(p =>
        {
            var (groupKey, groupLabel) = ResolvePermissionGroup(p.Name);
            return new AdminPermissionItemDto
            {
                PermissionId = p.PermissionId,
                Name = p.Name.ToUpper(),
                Description = p.Description,
                GroupKey = groupKey,
                GroupLabel = groupLabel
            };
        }).ToList();

        return (roleDtos, permDtos);
    }

    public async Task<(string RoleName, int PermissionCount)> UpdateRolePermissionsAsync(
        Guid callerId, long roleId, UpdateRolePermissionsRequest request)
    {
        await EnsureActiveAdminCallerAsync(callerId);

        var role = await _context.Roles
            .Include(r => r.RolePermissions)
            .FirstOrDefaultAsync(r => r.RoleId == roleId)
            ?? throw new NotFoundException("Không tìm thấy vai trò.");

        var upper = role.Name.ToUpper();
        if (upper == "ADMIN")
            throw new BadRequestException("Vai trò ADMIN luôn có toàn quyền hệ thống, không thể chỉnh sửa.");

        if (upper == "CUSTOMER")
            throw new BadRequestException("Không thể gán quyền quản trị cho vai trò CUSTOMER.");

        var permIds = request.PermissionIds?.Distinct().ToList() ?? new List<long>();
        var validPermIds = await _context.Permissions
            .Where(p => permIds.Contains(p.PermissionId))
            .Select(p => p.PermissionId)
            .ToListAsync();

        _context.RolePermissions.RemoveRange(role.RolePermissions);

        var now = DateTime.UtcNow;
        foreach (var pid in validPermIds)
        {
            _context.RolePermissions.Add(new RolePermission
            {
                RoleId = role.RoleId,
                PermissionId = pid,
                AssignedAt = now
            });
        }

        if (request.Description != null)
            role.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();

        await _context.SaveChangesAsync();
        return (upper, validPermIds.Count);
    }

    // ==================== SECURITY HELPERS ====================

    private async Task EnsureActiveAdminCallerAsync(Guid callerId)
    {
        var caller = await _context.Users
            .AsNoTracking()
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.UserId == callerId);

        if (caller == null || !caller.IsActive)
            throw new UnauthorizedException("Tài khoản quản trị không khả dụng.");

        bool isAdmin = caller.UserRoles.Any(ur => ur.Role != null && ur.Role.Name.Equals("ADMIN", StringComparison.OrdinalIgnoreCase));
        if (!isAdmin)
            throw new ForbiddenException("Chỉ tài khoản ADMIN mới được phép truy cập chức năng phân quyền.");
    }

    private async Task<int> CountOtherActiveAdminsAsync(Guid excludedUserId)
    {
        return await _context.Users
            .AsNoTracking()
            .CountAsync(u =>
                u.IsActive &&
                u.UserId != excludedUserId &&
                u.UserRoles.Any(ur => ur.Role.Name.ToUpper() == "ADMIN"));
    }

    private static (string key, string label) ResolvePermissionGroup(string permName)
    {
        var upper = (permName ?? string.Empty).ToUpper();
        if (upper.StartsWith("BOOKING")) return ("BOOKING", "Đơn đặt lịch & Thanh toán");
        if (upper.StartsWith("PORTFOLIO") || upper.StartsWith("ALBUM") || upper.StartsWith("PHOTO")) return ("PORTFOLIO", "Album & Thư viện ảnh");
        if (upper.StartsWith("BANNER")) return ("BANNER", "Banner trang chủ");
        if (upper.StartsWith("SERVICE")) return ("SERVICE", "Dịch vụ cưới");
        if (upper.StartsWith("PACKAGE")) return ("PACKAGE", "Gói cưới trọn gói");
        if (upper.StartsWith("TEMPLATE")) return ("TEMPLATE", "Mẫu thiệp cưới");
        if (upper.StartsWith("VIDEO")) return ("VIDEO", "Video cưới & Phim phóng sự");
        if (upper.StartsWith("REVIEW")) return ("REVIEW", "Đánh giá khách hàng");
        if (upper.StartsWith("USER") || upper.StartsWith("ROLE")) return ("USER", "Tài khoản & Hệ thống");
        return ("OTHER", "Quyền khác");
    }
}
