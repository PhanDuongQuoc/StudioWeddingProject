using Microsoft.EntityFrameworkCore;
using StudioWeddingServer.DTOs.AdminPageDTOs;
using StudioWeddingServer.Exceptions;
using StudioWeddingServer.Models;

namespace StudioWeddingServer.Services.AdminPageServices.AdminBannerServices;

public class AdminBannerService : IAdminBannerService
{
    private readonly StudioWeddingDbContext _context;

    public AdminBannerService(StudioWeddingDbContext context)
    {
        _context = context;
    }

    public async Task<PagedAdminResponse<AdminBannerDto>> GetBannersAsync(
        string? search, string? status, string? sortBy, string? sortDir, int page, int pageSize)
    {
        if (page < 1) page = 1;
        if (pageSize <= 0 || pageSize > 50) pageSize = 10;

        var query = _context.Banners
            .AsNoTracking()
            .Include(b => b.ImageBanners)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) && !status.Equals("ALL", StringComparison.OrdinalIgnoreCase))
        {
            var st = status.Trim().ToUpperInvariant();
            if (st == "ACTIVE") query = query.Where(b => b.IsActive);
            else if (st == "HIDDEN") query = query.Where(b => !b.IsActive);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(b =>
                b.Title.ToLower().Contains(term) ||
                (b.Description != null && b.Description.ToLower().Contains(term)));
        }

        var totalItems = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

        bool asc = string.Equals(sortDir, "asc", StringComparison.OrdinalIgnoreCase);
        query = (sortBy?.Trim().ToLowerInvariant()) switch
        {
            "title" => asc ? query.OrderBy(b => b.Title) : query.OrderByDescending(b => b.Title),
            "createdat" => asc ? query.OrderBy(b => b.CreatedAt) : query.OrderByDescending(b => b.CreatedAt),
            _ => asc
                ? query.OrderBy(b => b.DisplayOrder).ThenByDescending(b => b.CreatedAt)
                : query.OrderByDescending(b => b.DisplayOrder).ThenByDescending(b => b.CreatedAt)
        };

        var rows = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return new PagedAdminResponse<AdminBannerDto>
        {
            Success = true,
            Message = "Thành công.",
            Items = rows.Select(b => new AdminBannerDto
            {
                BannerId = b.BannerId,
                Title = b.Title,
                Description = b.Description,
                LinkUrl = b.LinkUrl,
                DisplayOrder = b.DisplayOrder,
                IsActive = b.IsActive,
                StartDate = b.StartDate,
                EndDate = b.EndDate,
                ImageCount = b.ImageBanners.Count,
                FirstImageUrl = b.ImageBanners.OrderBy(i => i.DisplayOrder).Select(i => i.ImageUrl).FirstOrDefault(),
                CreatedAt = b.CreatedAt,
                UpdatedAt = b.UpdatedAt
            }).ToList(),
            TotalItems = totalItems,
            Page = page,
            PageSize = pageSize,
            TotalPages = totalPages
        };
    }

    public async Task<long> CreateBannerAsync(UpsertBannerRequest request)
    {
        var now = DateTime.UtcNow;
        var banner = new Banner
        {
            Title = request.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            LinkUrl = string.IsNullOrWhiteSpace(request.LinkUrl) ? null : request.LinkUrl.Trim(),
            DisplayOrder = request.DisplayOrder,
            IsActive = request.IsActive,
            StartDate = NormalizeUtc(request.StartDate),
            EndDate = NormalizeUtc(request.EndDate),
            CreatedAt = now,
            UpdatedAt = now
        };

        _context.Banners.Add(banner);
        await _context.SaveChangesAsync();
        return banner.BannerId;
    }

    public async Task UpdateBannerAsync(long bannerId, UpsertBannerRequest request)
    {
        var banner = await _context.Banners.FirstOrDefaultAsync(b => b.BannerId == bannerId)
            ?? throw new NotFoundException("Không tìm thấy Banner.");

        banner.Title = request.Title.Trim();
        banner.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        banner.LinkUrl = string.IsNullOrWhiteSpace(request.LinkUrl) ? null : request.LinkUrl.Trim();
        banner.DisplayOrder = request.DisplayOrder;
        banner.IsActive = request.IsActive;
        banner.StartDate = NormalizeUtc(request.StartDate);
        banner.EndDate = NormalizeUtc(request.EndDate);
        banner.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteBannerAsync(long bannerId)
    {
        var banner = await _context.Banners
            .Include(b => b.ImageBanners)
            .FirstOrDefaultAsync(b => b.BannerId == bannerId)
            ?? throw new NotFoundException("Không tìm thấy Banner.");

        if (banner.ImageBanners.Count > 0)
            _context.ImageBanners.RemoveRange(banner.ImageBanners);

        _context.Banners.Remove(banner);
        await _context.SaveChangesAsync();
    }

    public async Task<List<AdminImageBannerDto>> GetBannerImagesAsync(long bannerId)
    {
        var exists = await _context.Banners.AnyAsync(b => b.BannerId == bannerId);
        if (!exists)
            throw new NotFoundException("Không tìm thấy Banner.");

        return await _context.ImageBanners
            .AsNoTracking()
            .Where(i => i.BannerId == bannerId)
            .OrderBy(i => i.DisplayOrder)
            .ThenBy(i => i.ImageBannerId)
            .Select(i => new AdminImageBannerDto
            {
                ImageBannerId = i.ImageBannerId,
                BannerId = i.BannerId,
                ImageUrl = i.ImageUrl,
                MobileImageUrl = i.MobileImageUrl,
                AltText = i.AltText,
                DisplayOrder = i.DisplayOrder,
                IsActive = i.IsActive,
                CreatedAt = i.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<long> AddBannerImageAsync(long bannerId, UpsertImageBannerRequest request)
    {
        var banner = await _context.Banners.FirstOrDefaultAsync(b => b.BannerId == bannerId)
            ?? throw new NotFoundException("Không tìm thấy Banner.");

        var maxOrder = await _context.ImageBanners
            .Where(i => i.BannerId == bannerId)
            .Select(i => (int?)i.DisplayOrder)
            .MaxAsync() ?? 0;

        var img = new ImageBanner
        {
            BannerId = bannerId,
            ImageUrl = request.ImageUrl.Trim(),
            MobileImageUrl = string.IsNullOrWhiteSpace(request.MobileImageUrl) ? null : request.MobileImageUrl.Trim(),
            AltText = string.IsNullOrWhiteSpace(request.AltText) ? null : request.AltText.Trim(),
            DisplayOrder = request.DisplayOrder > 0 ? request.DisplayOrder : maxOrder + 1,
            IsActive = request.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        _context.ImageBanners.Add(img);
        banner.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return img.ImageBannerId;
    }

    public async Task UpdateBannerImageAsync(long imageBannerId, UpsertImageBannerRequest request)
    {
        var img = await _context.ImageBanners.FirstOrDefaultAsync(i => i.ImageBannerId == imageBannerId)
            ?? throw new NotFoundException("Không tìm thấy ảnh Banner.");

        if (!string.IsNullOrWhiteSpace(request.ImageUrl))
            img.ImageUrl = request.ImageUrl.Trim();

        img.MobileImageUrl = string.IsNullOrWhiteSpace(request.MobileImageUrl) ? null : request.MobileImageUrl.Trim();
        img.AltText = string.IsNullOrWhiteSpace(request.AltText) ? null : request.AltText.Trim();
        img.DisplayOrder = request.DisplayOrder;
        img.IsActive = request.IsActive;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteBannerImageAsync(long imageBannerId)
    {
        var img = await _context.ImageBanners.FirstOrDefaultAsync(i => i.ImageBannerId == imageBannerId)
            ?? throw new NotFoundException("Không tìm thấy ảnh Banner.");

        _context.ImageBanners.Remove(img);
        await _context.SaveChangesAsync();
    }

    private static DateTime? NormalizeUtc(DateTime? value)
    {
        if (!value.HasValue) return null;
        return value.Value.Kind == DateTimeKind.Unspecified
            ? DateTime.SpecifyKind(value.Value, DateTimeKind.Utc)
            : value.Value.ToUniversalTime();
    }
}
