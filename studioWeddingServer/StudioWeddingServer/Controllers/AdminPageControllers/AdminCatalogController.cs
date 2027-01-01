using System.Globalization;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudioWeddingServer.DTOs.AdminPageDTOs;
using StudioWeddingServer.DTOs.NotificationDTOs;
using StudioWeddingServer.Models;
using StudioWeddingServer.Services.NotificationServices;

namespace StudioWeddingServer.Controllers.AdminPageControllers;

[ApiController]
[Route("api/admin/catalog")]
[Authorize(Roles = "ADMIN,STAFF,Admin,Staff")]
public class AdminCatalogController : ControllerBase
{
    private readonly StudioWeddingDbContext _context;
    private readonly INotificationService _notificationService;

    public AdminCatalogController(
        StudioWeddingDbContext context,
        INotificationService notificationService)
    {
        _context = context;
        _notificationService = notificationService;
    }

    // ==================== SERVICES ====================

    [HttpGet("services")]
    public async Task<ActionResult<PagedAdminResponse<AdminServiceDto>>> GetServices(
        [FromQuery] string? search = null,
        [FromQuery] string? status = "ALL",
        [FromQuery] string? sortBy = "createdAt",
        [FromQuery] string? sortDir = "desc",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize <= 0 || pageSize > 50) pageSize = 10;

        var query = _context.Services.AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) && status.ToUpper() != "ALL")
        {
            var st = status.Trim().ToUpper();
            if (st == "ACTIVE") query = query.Where(s => s.IsActive);
            else if (st == "HIDDEN") query = query.Where(s => !s.IsActive);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(s => s.Name.ToLower().Contains(term) || s.Slug.ToLower().Contains(term));
        }

        var totalItems = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

        bool asc = string.Equals(sortDir, "asc", StringComparison.OrdinalIgnoreCase);
        query = (sortBy?.Trim().ToLower()) switch
        {
            "name" => asc ? query.OrderBy(s => s.Name) : query.OrderByDescending(s => s.Name),
            "price" => asc ? query.OrderBy(s => s.Price) : query.OrderByDescending(s => s.Price),
            "durationminutes" => asc ? query.OrderBy(s => s.DurationMinutes) : query.OrderByDescending(s => s.DurationMinutes),
            _ => asc ? query.OrderBy(s => s.CreatedAt) : query.OrderByDescending(s => s.CreatedAt)
        };

        var rows = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(new PagedAdminResponse<AdminServiceDto>
        {
            Success = true,
            Message = "Thành công.",
            Items = rows.Select(s => new AdminServiceDto
            {
                ServiceId = s.ServiceId,
                Name = s.Name,
                Slug = s.Slug,
                Description = s.Description,
                Price = s.Price,
                DurationMinutes = s.DurationMinutes,
                ImageUrl = s.ImageUrl,
                IsActive = s.IsActive,
                CreatedAt = s.CreatedAt,
                UpdatedAt = s.UpdatedAt
            }).ToList(),
            TotalItems = totalItems,
            Page = page,
            PageSize = pageSize,
            TotalPages = totalPages
        });
    }

    [HttpGet("services/all")]
    public async Task<ActionResult<object>> GetAllServicesForSelect()
    {
        var items = await _context.Services
            .OrderBy(s => s.Name)
            .Select(s => new
            {
                serviceId = s.ServiceId,
                name = s.Name,
                price = s.Price,
                isActive = s.IsActive
            })
            .ToListAsync();

        return Ok(new { success = true, items });
    }

    [HttpPost("services")]
    public async Task<ActionResult<object>> CreateService([FromBody] UpsertServiceRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return BadRequest(new { success = false, message = "Tên dịch vụ không được để trống." });
        }

        if (request.Price < 0)
        {
            return BadRequest(new { success = false, message = "Giá dịch vụ không hợp lệ." });
        }

        var baseSlug = GenerateSlug(string.IsNullOrWhiteSpace(request.Slug) ? request.Name : request.Slug);
        var slug = await EnsureUniqueServiceSlugAsync(baseSlug, null);
        var now = DateTime.UtcNow;

        var entity = new Service
        {
            Name = request.Name.Trim(),
            Slug = slug,
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            Price = request.Price,
            DurationMinutes = request.DurationMinutes,
            ImageUrl = string.IsNullOrWhiteSpace(request.ImageUrl) ? null : request.ImageUrl.Trim(),
            IsActive = request.IsActive,
            CreatedAt = now,
            UpdatedAt = now
        };

        _context.Services.Add(entity);
        await _context.SaveChangesAsync();

        if (entity.IsActive)
        {
            var priceText = string.Format(CultureInfo.GetCultureInfo("vi-VN"), "{0:N0} đ", entity.Price);
            await _notificationService.PublishAsync(new PublishNotificationRequest
            {
                EventType = "SERVICE",
                ActionType = "CREATED",
                Title = $"Dịch vụ cưới mới: {entity.Name}",
                Message = !string.IsNullOrWhiteSpace(entity.Description)
                    ? entity.Description
                    : $"Giá tham khảo {priceText} — Xem chi tiết dịch vụ mới tại Hỷ Sự Studio.",
                ThumbnailUrl = entity.ImageUrl,
                LinkUrl = $"/dich-vu/{entity.Slug}",
                EntityId = entity.ServiceId,
                CreatedBy = TryGetCurrentUserId()
            });
        }

        return Ok(new { success = true, message = "Đã thêm dịch vụ mới.", serviceId = entity.ServiceId });
    }

    [HttpPut("services/{serviceId:long}")]
    public async Task<ActionResult<object>> UpdateService(long serviceId, [FromBody] UpsertServiceRequest request)
    {
        var entity = await _context.Services.FirstOrDefaultAsync(s => s.ServiceId == serviceId);
        if (entity == null)
        {
            return NotFound(new { success = false, message = "Không tìm thấy dịch vụ." });
        }

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return BadRequest(new { success = false, message = "Tên dịch vụ không được để trống." });
        }

        var baseSlug = GenerateSlug(string.IsNullOrWhiteSpace(request.Slug) ? request.Name : request.Slug);

        entity.Name = request.Name.Trim();
        entity.Slug = await EnsureUniqueServiceSlugAsync(baseSlug, serviceId);
        entity.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        entity.Price = request.Price;
        entity.DurationMinutes = request.DurationMinutes;
        entity.ImageUrl = string.IsNullOrWhiteSpace(request.ImageUrl) ? null : request.ImageUrl.Trim();
        entity.IsActive = request.IsActive;
        entity.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        if (entity.IsActive)
        {
            var priceText = string.Format(CultureInfo.GetCultureInfo("vi-VN"), "{0:N0} đ", entity.Price);
            await _notificationService.PublishAsync(new PublishNotificationRequest
            {
                EventType = "SERVICE",
                ActionType = "UPDATED",
                Title = $"Cập nhật dịch vụ: {entity.Name}",
                Message = $"Mức giá hiện tại {priceText} — Thông tin dịch vụ vừa được cập nhật mới.",
                ThumbnailUrl = entity.ImageUrl,
                LinkUrl = $"/dich-vu/{entity.Slug}",
                EntityId = entity.ServiceId,
                CreatedBy = TryGetCurrentUserId()
            });
        }

        return Ok(new { success = true, message = "Đã cập nhật dịch vụ." });
    }

    [HttpDelete("services/{serviceId:long}")]
    public async Task<ActionResult<object>> DeleteService(long serviceId)
    {
        var entity = await _context.Services
            .Include(s => s.BookingItems)
            .Include(s => s.PackageServices)
            .FirstOrDefaultAsync(s => s.ServiceId == serviceId);

        if (entity == null)
        {
            return NotFound(new { success = false, message = "Không tìm thấy dịch vụ." });
        }

        if (entity.BookingItems.Count > 0)
        {
            return BadRequest(new
            {
                success = false,
                message = "Dịch vụ đã có đơn đặt lịch phát sinh, vui lòng chọn Ẩn thay vì xóa."
            });
        }

        if (entity.PackageServices.Count > 0)
        {
            _context.PackageServices.RemoveRange(entity.PackageServices);
        }

        _context.Services.Remove(entity);
        await _context.SaveChangesAsync();
        return Ok(new { success = true, message = "Đã xóa dịch vụ." });
    }

    // ==================== PACKAGES ====================

    [HttpGet("packages")]
    public async Task<ActionResult<PagedAdminResponse<AdminPackageDto>>> GetPackages(
        [FromQuery] string? search = null,
        [FromQuery] string? status = "ALL",
        [FromQuery] string? sortBy = "createdAt",
        [FromQuery] string? sortDir = "desc",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize <= 0 || pageSize > 50) pageSize = 10;

        var query = _context.Packages
            .Include(p => p.PackageServices)
                .ThenInclude(ps => ps.Service)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) && status.ToUpper() != "ALL")
        {
            var st = status.Trim().ToUpper();
            if (st == "ACTIVE") query = query.Where(p => p.IsActive);
            else if (st == "HIDDEN") query = query.Where(p => !p.IsActive);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(p => p.Name.ToLower().Contains(term) || p.Slug.ToLower().Contains(term));
        }

        var totalItems = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

        bool asc = string.Equals(sortDir, "asc", StringComparison.OrdinalIgnoreCase);
        query = (sortBy?.Trim().ToLower()) switch
        {
            "name" => asc ? query.OrderBy(p => p.Name) : query.OrderByDescending(p => p.Name),
            "price" => asc ? query.OrderBy(p => p.Price) : query.OrderByDescending(p => p.Price),
            _ => asc ? query.OrderBy(p => p.CreatedAt) : query.OrderByDescending(p => p.CreatedAt)
        };

        var rows = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(new PagedAdminResponse<AdminPackageDto>
        {
            Success = true,
            Message = "Thành công.",
            Items = rows.Select(p => new AdminPackageDto
            {
                PackageId = p.PackageId,
                Name = p.Name,
                Slug = p.Slug,
                Description = p.Description,
                Price = p.Price,
                ImageUrl = p.ImageUrl,
                IsActive = p.IsActive,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt,
                IncludedServices = p.PackageServices.Select(ps => new AdminPackageServiceItemDto
                {
                    ServiceId = ps.ServiceId,
                    ServiceName = ps.Service?.Name ?? $"Dịch vụ #{ps.ServiceId}",
                    ServicePrice = ps.Service?.Price ?? 0,
                    Quantity = ps.Quantity
                }).ToList()
            }).ToList(),
            TotalItems = totalItems,
            Page = page,
            PageSize = pageSize,
            TotalPages = totalPages
        });
    }

    [HttpPost("packages")]
    public async Task<ActionResult<object>> CreatePackage([FromBody] UpsertPackageRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return BadRequest(new { success = false, message = "Tên gói cưới không được để trống." });
        }

        var baseSlug = GenerateSlug(string.IsNullOrWhiteSpace(request.Slug) ? request.Name : request.Slug);
        var slug = await EnsureUniquePackageSlugAsync(baseSlug, null);
        var now = DateTime.UtcNow;

        var pkg = new Package
        {
            Name = request.Name.Trim(),
            Slug = slug,
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            Price = request.Price,
            ImageUrl = string.IsNullOrWhiteSpace(request.ImageUrl) ? null : request.ImageUrl.Trim(),
            IsActive = request.IsActive,
            CreatedAt = now,
            UpdatedAt = now
        };

        _context.Packages.Add(pkg);
        await _context.SaveChangesAsync();

        if (request.Services != null && request.Services.Count > 0)
        {
            var distinctLinks = request.Services
                .Where(s => s.ServiceId > 0 && s.Quantity > 0)
                .GroupBy(s => s.ServiceId)
                .Select(g => new PackageService
                {
                    PackageId = pkg.PackageId,
                    ServiceId = g.Key,
                    Quantity = g.First().Quantity
                })
                .ToList();

            _context.PackageServices.AddRange(distinctLinks);
            await _context.SaveChangesAsync();
        }

        if (pkg.IsActive)
        {
            var priceText = string.Format(CultureInfo.GetCultureInfo("vi-VN"), "{0:N0} đ", pkg.Price);
            await _notificationService.PublishAsync(new PublishNotificationRequest
            {
                EventType = "PACKAGE",
                ActionType = "CREATED",
                Title = $"Gói cưới mới: {pkg.Name}",
                Message = !string.IsNullOrWhiteSpace(pkg.Description)
                    ? pkg.Description
                    : $"Trọn gói {priceText} — Khám phá quyền lợi ưu đãi mới cho ngày trọng đại.",
                ThumbnailUrl = pkg.ImageUrl,
                LinkUrl = $"/goi-cuoi/{pkg.Slug}",
                EntityId = pkg.PackageId,
                CreatedBy = TryGetCurrentUserId()
            });
        }

        return Ok(new { success = true, message = "Đã tạo gói cưới mới.", packageId = pkg.PackageId });
    }

    [HttpPut("packages/{packageId:long}")]
    public async Task<ActionResult<object>> UpdatePackage(long packageId, [FromBody] UpsertPackageRequest request)
    {
        var pkg = await _context.Packages
            .Include(p => p.PackageServices)
            .FirstOrDefaultAsync(p => p.PackageId == packageId);

        if (pkg == null)
        {
            return NotFound(new { success = false, message = "Không tìm thấy gói cưới." });
        }

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return BadRequest(new { success = false, message = "Tên gói cưới không được để trống." });
        }

        var baseSlug = GenerateSlug(string.IsNullOrWhiteSpace(request.Slug) ? request.Name : request.Slug);

        pkg.Name = request.Name.Trim();
        pkg.Slug = await EnsureUniquePackageSlugAsync(baseSlug, packageId);
        pkg.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        pkg.Price = request.Price;
        pkg.ImageUrl = string.IsNullOrWhiteSpace(request.ImageUrl) ? null : request.ImageUrl.Trim();
        pkg.IsActive = request.IsActive;
        pkg.UpdatedAt = DateTime.UtcNow;

        _context.PackageServices.RemoveRange(pkg.PackageServices);

        if (request.Services != null && request.Services.Count > 0)
        {
            var distinctLinks = request.Services
                .Where(s => s.ServiceId > 0 && s.Quantity > 0)
                .GroupBy(s => s.ServiceId)
                .Select(g => new PackageService
                {
                    PackageId = pkg.PackageId,
                    ServiceId = g.Key,
                    Quantity = g.First().Quantity
                })
                .ToList();

            _context.PackageServices.AddRange(distinctLinks);
        }

        await _context.SaveChangesAsync();

        if (pkg.IsActive)
        {
            var priceText = string.Format(CultureInfo.GetCultureInfo("vi-VN"), "{0:N0} đ", pkg.Price);
            await _notificationService.PublishAsync(new PublishNotificationRequest
            {
                EventType = "PACKAGE",
                ActionType = "UPDATED",
                Title = $"Cập nhật gói cưới: {pkg.Name}",
                Message = $"Trọn gói {priceText} — Chi tiết và ưu đãi gói cưới vừa được cập nhật.",
                ThumbnailUrl = pkg.ImageUrl,
                LinkUrl = $"/goi-cuoi/{pkg.Slug}",
                EntityId = pkg.PackageId,
                CreatedBy = TryGetCurrentUserId()
            });
        }

        return Ok(new { success = true, message = "Đã cập nhật gói cưới." });
    }

    [HttpDelete("packages/{packageId:long}")]
    public async Task<ActionResult<object>> DeletePackage(long packageId)
    {
        var pkg = await _context.Packages
            .Include(p => p.BookingItems)
            .Include(p => p.PackageServices)
            .FirstOrDefaultAsync(p => p.PackageId == packageId);

        if (pkg == null)
        {
            return NotFound(new { success = false, message = "Không tìm thấy gói cưới." });
        }

        if (pkg.BookingItems.Count > 0)
        {
            return BadRequest(new
            {
                success = false,
                message = "Gói cưới đã có đơn đặt lịch phát sinh, vui lòng chọn Ẩn thay vì xóa."
            });
        }

        _context.PackageServices.RemoveRange(pkg.PackageServices);
        _context.Packages.Remove(pkg);
        await _context.SaveChangesAsync();
        return Ok(new { success = true, message = "Đã xóa gói cưới." });
    }

    private Guid? TryGetCurrentUserId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(raw, out var id) ? id : null;
    }

    private async Task<string> EnsureUniqueServiceSlugAsync(string baseSlug, long? excludeId)
    {
        var candidate = baseSlug;
        int suffix = 2;
        while (await _context.Services.AnyAsync(s => s.Slug == candidate && (!excludeId.HasValue || s.ServiceId != excludeId.Value)))
        {
            candidate = $"{baseSlug}-{suffix++}";
        }
        return candidate;
    }

    private async Task<string> EnsureUniquePackageSlugAsync(string baseSlug, long? excludeId)
    {
        var candidate = baseSlug;
        int suffix = 2;
        while (await _context.Packages.AnyAsync(p => p.Slug == candidate && (!excludeId.HasValue || p.PackageId != excludeId.Value)))
        {
            candidate = $"{baseSlug}-{suffix++}";
        }
        return candidate;
    }

    private static string GenerateSlug(string input)
    {
        var normalized = input.Trim().ToLowerInvariant()
            .Replace('đ', 'd')
            .Normalize(NormalizationForm.FormD);

        var sb = new StringBuilder();
        foreach (var c in normalized)
        {
            var cat = CharUnicodeInfo.GetUnicodeCategory(c);
            if (cat != UnicodeCategory.NonSpacingMark)
            {
                sb.Append(c);
            }
        }

        var clean = Regex.Replace(sb.ToString().Normalize(NormalizationForm.FormC), @"[^a-z0-9\s-]", "");
        clean = Regex.Replace(clean, @"\s+", "-").Trim('-');
        clean = Regex.Replace(clean, @"-+", "-");
        return string.IsNullOrWhiteSpace(clean) ? $"item-{DateTime.UtcNow.Ticks}" : clean;
    }
}
