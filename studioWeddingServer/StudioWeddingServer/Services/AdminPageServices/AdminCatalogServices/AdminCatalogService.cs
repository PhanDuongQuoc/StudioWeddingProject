using System.Globalization;
using Microsoft.EntityFrameworkCore;
using StudioWeddingServer.DTOs.AdminPageDTOs;
using StudioWeddingServer.DTOs.NotificationDTOs;
using StudioWeddingServer.Exceptions;
using StudioWeddingServer.Helpers;
using StudioWeddingServer.Models;
using StudioWeddingServer.Services.NotificationServices;

namespace StudioWeddingServer.Services.AdminPageServices.AdminCatalogServices;

public class AdminCatalogService : IAdminCatalogService
{
    private readonly StudioWeddingDbContext _context;
    private readonly INotificationService _notificationService;

    public AdminCatalogService(
        StudioWeddingDbContext context,
        INotificationService notificationService)
    {
        _context = context;
        _notificationService = notificationService;
    }

    // ==================== SERVICES ====================

    public async Task<PagedAdminResponse<AdminServiceDto>> GetServicesAsync(
        string? search, string? status, string? sortBy, string? sortDir, int page, int pageSize)
    {
        if (page < 1) page = 1;
        if (pageSize <= 0 || pageSize > 50) pageSize = 10;

        var query = _context.Services.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) && !status.Equals("ALL", StringComparison.OrdinalIgnoreCase))
        {
            var st = status.Trim().ToUpperInvariant();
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
        query = (sortBy?.Trim().ToLowerInvariant()) switch
        {
            "name" => asc ? query.OrderBy(s => s.Name) : query.OrderByDescending(s => s.Name),
            "price" => asc ? query.OrderBy(s => s.Price) : query.OrderByDescending(s => s.Price),
            "durationminutes" => asc ? query.OrderBy(s => s.DurationMinutes) : query.OrderByDescending(s => s.DurationMinutes),
            _ => asc ? query.OrderBy(s => s.CreatedAt) : query.OrderByDescending(s => s.CreatedAt)
        };

        var rows = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return new PagedAdminResponse<AdminServiceDto>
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
        };
    }

    public async Task<List<object>> GetAllServicesForSelectAsync()
    {
        return await _context.Services
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .Select(s => (object)new
            {
                serviceId = s.ServiceId,
                name = s.Name,
                price = s.Price,
                isActive = s.IsActive
            })
            .ToListAsync();
    }

    public async Task<long> CreateServiceAsync(UpsertServiceRequest request, Guid? actorUserId)
    {
        var baseSlug = SlugHelper.Generate(string.IsNullOrWhiteSpace(request.Slug) ? request.Name : request.Slug, "service");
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
                CreatedBy = actorUserId
            });
        }

        return entity.ServiceId;
    }

    public async Task UpdateServiceAsync(long serviceId, UpsertServiceRequest request, Guid? actorUserId)
    {
        var entity = await _context.Services.FirstOrDefaultAsync(s => s.ServiceId == serviceId)
            ?? throw new NotFoundException("Không tìm thấy dịch vụ.");

        var baseSlug = SlugHelper.Generate(string.IsNullOrWhiteSpace(request.Slug) ? request.Name : request.Slug, "service");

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
                CreatedBy = actorUserId
            });
        }
    }

    public async Task DeleteServiceAsync(long serviceId)
    {
        var entity = await _context.Services
            .Include(s => s.BookingItems)
            .Include(s => s.PackageServices)
            .FirstOrDefaultAsync(s => s.ServiceId == serviceId)
            ?? throw new NotFoundException("Không tìm thấy dịch vụ.");

        if (entity.BookingItems.Count > 0)
            throw new BadRequestException("Dịch vụ đã có đơn đặt lịch phát sinh, vui lòng chọn Ẩn thay vì xóa.");

        if (entity.PackageServices.Count > 0)
            _context.PackageServices.RemoveRange(entity.PackageServices);

        _context.Services.Remove(entity);
        await _context.SaveChangesAsync();
    }

    // ==================== PACKAGES ====================

    public async Task<PagedAdminResponse<AdminPackageDto>> GetPackagesAsync(
        string? search, string? status, string? sortBy, string? sortDir, int page, int pageSize)
    {
        if (page < 1) page = 1;
        if (pageSize <= 0 || pageSize > 50) pageSize = 10;

        var query = _context.Packages
            .AsNoTracking()
            .Include(p => p.PackageServices)
                .ThenInclude(ps => ps.Service)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) && !status.Equals("ALL", StringComparison.OrdinalIgnoreCase))
        {
            var st = status.Trim().ToUpperInvariant();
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
        query = (sortBy?.Trim().ToLowerInvariant()) switch
        {
            "name" => asc ? query.OrderBy(p => p.Name) : query.OrderByDescending(p => p.Name),
            "price" => asc ? query.OrderBy(p => p.Price) : query.OrderByDescending(p => p.Price),
            _ => asc ? query.OrderBy(p => p.CreatedAt) : query.OrderByDescending(p => p.CreatedAt)
        };

        var rows = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return new PagedAdminResponse<AdminPackageDto>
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
        };
    }

    public async Task<long> CreatePackageAsync(UpsertPackageRequest request, Guid? actorUserId)
    {
        var baseSlug = SlugHelper.Generate(string.IsNullOrWhiteSpace(request.Slug) ? request.Name : request.Slug, "package");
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
                CreatedBy = actorUserId
            });
        }

        return pkg.PackageId;
    }

    public async Task UpdatePackageAsync(long packageId, UpsertPackageRequest request, Guid? actorUserId)
    {
        var pkg = await _context.Packages
            .Include(p => p.PackageServices)
            .FirstOrDefaultAsync(p => p.PackageId == packageId)
            ?? throw new NotFoundException("Không tìm thấy gói cưới.");

        var baseSlug = SlugHelper.Generate(string.IsNullOrWhiteSpace(request.Slug) ? request.Name : request.Slug, "package");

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
                CreatedBy = actorUserId
            });
        }
    }

    public async Task DeletePackageAsync(long packageId)
    {
        var pkg = await _context.Packages
            .Include(p => p.BookingItems)
            .Include(p => p.PackageServices)
            .FirstOrDefaultAsync(p => p.PackageId == packageId)
            ?? throw new NotFoundException("Không tìm thấy gói cưới.");

        if (pkg.BookingItems.Count > 0)
            throw new BadRequestException("Gói cưới đã có đơn đặt lịch phát sinh, vui lòng chọn Ẩn thay vì xóa.");

        _context.PackageServices.RemoveRange(pkg.PackageServices);
        _context.Packages.Remove(pkg);
        await _context.SaveChangesAsync();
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
}
