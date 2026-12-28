using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudioWeddingServer.DTOs.AdminPageDTOs;
using StudioWeddingServer.Models;

namespace StudioWeddingServer.Controllers.AdminPageControllers;

[ApiController]
[Route("api/admin/rbac")]
[Authorize(Roles = "ADMIN,Admin")]
public class AdminUserRoleController : ControllerBase
{
    private readonly StudioWeddingDbContext _context;

    public AdminUserRoleController(StudioWeddingDbContext context)
    {
        _context = context;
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
        var (callerId, callerError) = await VerifyActiveAdminCallerAsync();
        if (callerError != null) return callerError;

        if (page < 1) page = 1;
        if (pageSize <= 0 || pageSize > 50) pageSize = 10;

        var query = _context.Users
            .AsNoTracking()
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(role) && !role.Equals("ALL", StringComparison.OrdinalIgnoreCase))
        {
            var roleUpper = role.Trim().ToUpper();
            query = query.Where(u => u.UserRoles.Any(ur => ur.Role.Name.ToUpper() == roleUpper));
        }

        if (!string.IsNullOrWhiteSpace(status) && !status.Equals("ALL", StringComparison.OrdinalIgnoreCase))
        {
            var st = status.Trim().ToUpper();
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
        query = (sortBy?.Trim().ToLower()) switch
        {
            "username" => asc ? query.OrderBy(u => u.Username) : query.OrderByDescending(u => u.Username),
            "fullname" => asc ? query.OrderBy(u => u.FullName) : query.OrderByDescending(u => u.FullName),
            "email" => asc ? query.OrderBy(u => u.Email) : query.OrderByDescending(u => u.Email),
            "isactive" => asc ? query.OrderBy(u => u.IsActive) : query.OrderByDescending(u => u.IsActive),
            _ => asc ? query.OrderBy(u => u.CreatedAt) : query.OrderByDescending(u => u.CreatedAt)
        };

        var rows = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var items = rows.Select(u => new AdminAccountRowDto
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
        }).ToList();

        return Ok(new PagedAdminResponse<AdminAccountRowDto>
        {
            Success = true,
            Message = "Thành công.",
            Items = items,
            TotalItems = totalItems,
            Page = page,
            PageSize = pageSize,
            TotalPages = totalPages
        });
    }

    [HttpPost("users")]
    public async Task<ActionResult<object>> CreateAccount([FromBody] CreateAdminAccountRequest request)
    {
        var (_, callerError) = await VerifyActiveAdminCallerAsync();
        if (callerError != null) return callerError;

        var username = request.Username?.Trim() ?? string.Empty;
        var email = request.Email?.Trim().ToLower() ?? string.Empty;
        var password = request.Password ?? string.Empty;

        if (username.Length < 3)
        {
            return BadRequest(new { success = false, message = "Tên đăng nhập phải có ít nhất 3 ký tự." });
        }

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
        {
            return BadRequest(new { success = false, message = "Địa chỉ email không hợp lệ." });
        }

        if (password.Length < 6)
        {
            return BadRequest(new { success = false, message = "Mật khẩu phải có ít nhất 6 ký tự." });
        }

        var roleIds = request.RoleIds?.Distinct().ToList() ?? new List<long>();
        if (roleIds.Count == 0)
        {
            return BadRequest(new { success = false, message = "Vui lòng chọn ít nhất một vai trò cho tài khoản." });
        }

        var existsUsername = await _context.Users.AnyAsync(u => u.Username.ToLower() == username.ToLower());
        if (existsUsername)
        {
            return BadRequest(new { success = false, message = "Tên đăng nhập đã tồn tại trong hệ thống." });
        }

        var existsEmail = await _context.Users.AnyAsync(u => u.Email.ToLower() == email);
        if (existsEmail)
        {
            return BadRequest(new { success = false, message = "Email này đã được đăng ký cho tài khoản khác." });
        }

        var validRoleIds = await _context.Roles
            .Where(r => roleIds.Contains(r.RoleId))
            .Select(r => r.RoleId)
            .ToListAsync();

        if (validRoleIds.Count == 0)
        {
            return BadRequest(new { success = false, message = "Vai trò đã chọn không hợp lệ." });
        }

        var now = DateTime.UtcNow;
        var user = new User
        {
            UserId = Guid.NewGuid(),
            Username = username,
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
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
        return Ok(new { success = true, message = $"Đã tạo tài khoản {user.Username} thành công.", userId = user.UserId });
    }

    [HttpPut("users/{userId:guid}/roles")]
    public async Task<ActionResult<object>> UpdateAccountRoles(Guid userId, [FromBody] UpdateAccountRolesRequest request)
    {
        var (callerId, callerError) = await VerifyActiveAdminCallerAsync();
        if (callerError != null) return callerError;

        var target = await _context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.UserId == userId);

        if (target == null)
        {
            return NotFound(new { success = false, message = "Không tìm thấy tài khoản." });
        }

        var newRoleIds = request.RoleIds?.Distinct().ToList() ?? new List<long>();
        if (newRoleIds.Count == 0)
        {
            return BadRequest(new { success = false, message = "Tài khoản phải có ít nhất một vai trò." });
        }

        var selectedRoles = await _context.Roles
            .Where(r => newRoleIds.Contains(r.RoleId))
            .ToListAsync();

        if (selectedRoles.Count == 0)
        {
            return BadRequest(new { success = false, message = "Không tìm thấy vai trò hợp lệ." });
        }

        bool targetWasAdmin = target.UserRoles.Any(ur => ur.Role != null && ur.Role.Name.Equals("ADMIN", StringComparison.OrdinalIgnoreCase));
        bool targetWillBeAdmin = selectedRoles.Any(r => r.Name.Equals("ADMIN", StringComparison.OrdinalIgnoreCase));

        // Guard 1: Prevent self-demotion
        if (target.UserId == callerId && !targetWillBeAdmin)
        {
            return BadRequest(new
            {
                success = false,
                message = "Không thể tự gỡ vai trò ADMIN khỏi tài khoản đang đăng nhập."
            });
        }

        // Guard 2: Prevent removing the last active ADMIN
        if (targetWasAdmin && !targetWillBeAdmin)
        {
            var otherActiveAdmins = await CountOtherActiveAdminsAsync(target.UserId);
            if (otherActiveAdmins == 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Không thể hạ quyền tài khoản ADMIN hoạt động cuối cùng trong hệ thống."
                });
            }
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

        return Ok(new { success = true, message = $"Đã cập nhật vai trò cho tài khoản {target.Username}." });
    }

    [HttpPut("users/{userId:guid}/status")]
    public async Task<ActionResult<object>> UpdateAccountStatus(Guid userId, [FromBody] UpdateAccountStatusRequest request)
    {
        var (callerId, callerError) = await VerifyActiveAdminCallerAsync();
        if (callerError != null) return callerError;

        var target = await _context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.UserId == userId);

        if (target == null)
        {
            return NotFound(new { success = false, message = "Không tìm thấy tài khoản." });
        }

        if (!request.IsActive)
        {
            if (target.UserId == callerId)
            {
                return BadRequest(new { success = false, message = "Không thể tự khóa tài khoản đang đăng nhập." });
            }

            bool isTargetAdmin = target.UserRoles.Any(ur => ur.Role != null && ur.Role.Name.Equals("ADMIN", StringComparison.OrdinalIgnoreCase));
            if (isTargetAdmin)
            {
                var otherActiveAdmins = await CountOtherActiveAdminsAsync(target.UserId);
                if (otherActiveAdmins == 0)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Không thể khóa tài khoản ADMIN hoạt động cuối cùng trong hệ thống."
                    });
                }
            }
        }

        target.IsActive = request.IsActive;
        target.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return Ok(new
        {
            success = true,
            message = request.IsActive
                ? $"Đã mở khóa tài khoản {target.Username}."
                : $"Đã khóa tài khoản {target.Username}."
        });
    }

    [HttpPut("users/{userId:guid}/password")]
    public async Task<ActionResult<object>> ResetAccountPassword(Guid userId, [FromBody] ResetAccountPasswordRequest request)
    {
        var (_, callerError) = await VerifyActiveAdminCallerAsync();
        if (callerError != null) return callerError;

        if (string.IsNullOrWhiteSpace(request.NewPassword) || request.NewPassword.Length < 6)
        {
            return BadRequest(new { success = false, message = "Mật khẩu mới phải có ít nhất 6 ký tự." });
        }

        var target = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
        if (target == null)
        {
            return NotFound(new { success = false, message = "Không tìm thấy tài khoản." });
        }

        target.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        target.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return Ok(new { success = true, message = $"Đã đặt lại mật khẩu cho tài khoản {target.Username}." });
    }

    // ==================== ROLES & PERMISSIONS MATRIX ====================

    [HttpGet("roles")]
    public async Task<ActionResult<object>> GetRolesAndPermissions()
    {
        var (_, callerError) = await VerifyActiveAdminCallerAsync();
        if (callerError != null) return callerError;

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

        return Ok(new
        {
            success = true,
            message = "Thành công.",
            roles = roleDtos,
            permissions = permDtos
        });
    }

    [HttpPut("roles/{roleId:long}/permissions")]
    public async Task<ActionResult<object>> UpdateRolePermissions(long roleId, [FromBody] UpdateRolePermissionsRequest request)
    {
        var (_, callerError) = await VerifyActiveAdminCallerAsync();
        if (callerError != null) return callerError;

        var role = await _context.Roles
            .Include(r => r.RolePermissions)
            .FirstOrDefaultAsync(r => r.RoleId == roleId);

        if (role == null)
        {
            return NotFound(new { success = false, message = "Không tìm thấy vai trò." });
        }

        var upper = role.Name.ToUpper();
        if (upper == "ADMIN")
        {
            return BadRequest(new { success = false, message = "Vai trò ADMIN luôn có toàn quyền hệ thống, không thể chỉnh sửa." });
        }
        if (upper == "CUSTOMER")
        {
            return BadRequest(new { success = false, message = "Không thể gán quyền quản trị cho vai trò CUSTOMER." });
        }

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
        {
            role.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        }

        await _context.SaveChangesAsync();

        return Ok(new
        {
            success = true,
            message = $"Đã lưu {validPermIds.Count} quyền cho vai trò {upper}."
        });
    }

    // ==================== SECURITY HELPERS ====================

    private async Task<(Guid callerId, ActionResult? error)> VerifyActiveAdminCallerAsync()
    {
        var rawId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(rawId, out var callerId))
        {
            return (Guid.Empty, Unauthorized(new { success = false, message = "Phiên đăng nhập không hợp lệ." }));
        }

        var caller = await _context.Users
            .AsNoTracking()
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.UserId == callerId);

        if (caller == null || !caller.IsActive)
        {
            return (Guid.Empty, Unauthorized(new { success = false, message = "Tài khoản quản trị không khả dụng." }));
        }

        bool isAdmin = caller.UserRoles.Any(ur => ur.Role != null && ur.Role.Name.Equals("ADMIN", StringComparison.OrdinalIgnoreCase));
        if (!isAdmin)
        {
            return (Guid.Empty, StatusCode(StatusCodes.Status403Forbidden, new
            {
                success = false,
                message = "Chỉ tài khoản ADMIN mới được phép truy cập chức năng phân quyền."
            }));
        }

        return (callerId, null);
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
