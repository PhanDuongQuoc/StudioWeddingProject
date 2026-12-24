using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudioWeddingServer.DTOs.AdminPageDTOs;
using StudioWeddingServer.Models;

namespace StudioWeddingServer.Controllers.AdminPageControllers;

[ApiController]
[Route("api/admin/banner")]
[Authorize(Roles = "ADMIN,STAFF,Admin,Staff")]
public class AdminBannerController : ControllerBase
{
    private readonly StudioWeddingDbContext _context;

    public AdminBannerController(StudioWeddingDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<PagedAdminResponse<AdminBannerDto>>> GetBanners(
        [FromQuery] string? search = null,
        [FromQuery] string? status = "ALL",
        [FromQuery] string? sortBy = "displayOrder",
        [FromQuery] string? sortDir = "asc",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize <= 0 || pageSize > 50) pageSize = 10;

        var query = _context.Banners
            .Include(b => b.ImageBanners)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) && status.ToUpper() != "ALL")
        {
            var st = status.Trim().ToUpper();
            if (st == "ACTIVE") query = query.Where(b => b.IsActive);
            else if (st == "HIDDEN") query = query.Where(b => !b.IsActive);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(b => b.Title.ToLower().Contains(term) || (b.Description != null && b.Description.ToLower().Contains(term)));
        }

        var totalItems = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

        bool asc = string.Equals(sortDir, "asc", StringComparison.OrdinalIgnoreCase);
        query = (sortBy?.Trim().ToLower()) switch
        {
            "title" => asc ? query.OrderBy(b => b.Title) : query.OrderByDescending(b => b.Title),
            "createdat" => asc ? query.OrderBy(b => b.CreatedAt) : query.OrderByDescending(b => b.CreatedAt),
            _ => asc
                ? query.OrderBy(b => b.DisplayOrder).ThenByDescending(b => b.CreatedAt)
                : query.OrderByDescending(b => b.DisplayOrder).ThenByDescending(b => b.CreatedAt)
        };

        var rows = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(new PagedAdminResponse<AdminBannerDto>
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
        });
    }

    [HttpPost]
    public async Task<ActionResult<object>> CreateBanner([FromBody] UpsertBannerRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return BadRequest(new { success = false, message = "Tiêu đề Banner không được để trống." });
        }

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

        return Ok(new { success = true, message = "Đã tạo Banner mới.", bannerId = banner.BannerId });
    }

    [HttpPut("{bannerId:long}")]
    public async Task<ActionResult<object>> UpdateBanner(long bannerId, [FromBody] UpsertBannerRequest request)
    {
        var banner = await _context.Banners.FirstOrDefaultAsync(b => b.BannerId == bannerId);
        if (banner == null)
        {
            return NotFound(new { success = false, message = "Không tìm thấy Banner." });
        }

        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return BadRequest(new { success = false, message = "Tiêu đề Banner không được để trống." });
        }

        banner.Title = request.Title.Trim();
        banner.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        banner.LinkUrl = string.IsNullOrWhiteSpace(request.LinkUrl) ? null : request.LinkUrl.Trim();
        banner.DisplayOrder = request.DisplayOrder;
        banner.IsActive = request.IsActive;
        banner.StartDate = NormalizeUtc(request.StartDate);
        banner.EndDate = NormalizeUtc(request.EndDate);
        banner.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return Ok(new { success = true, message = "Đã cập nhật Banner." });
    }

    [HttpDelete("{bannerId:long}")]
    public async Task<ActionResult<object>> DeleteBanner(long bannerId)
    {
        var banner = await _context.Banners
            .Include(b => b.ImageBanners)
            .FirstOrDefaultAsync(b => b.BannerId == bannerId);

        if (banner == null)
        {
            return NotFound(new { success = false, message = "Không tìm thấy Banner." });
        }

        if (banner.ImageBanners.Count > 0)
        {
            _context.ImageBanners.RemoveRange(banner.ImageBanners);
        }

        _context.Banners.Remove(banner);
        await _context.SaveChangesAsync();
        return Ok(new { success = true, message = "Đã xóa Banner và toàn bộ ảnh đi kèm." });
    }

    // ==================== BANNER IMAGES ====================

    [HttpGet("{bannerId:long}/images")]
    public async Task<ActionResult<object>> GetBannerImages(long bannerId)
    {
        var exists = await _context.Banners.AnyAsync(b => b.BannerId == bannerId);
        if (!exists)
        {
            return NotFound(new { success = false, message = "Không tìm thấy Banner." });
        }

        var images = await _context.ImageBanners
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

        return Ok(new { success = true, message = "Thành công.", items = images });
    }

    [HttpPost("{bannerId:long}/images")]
    public async Task<ActionResult<object>> AddBannerImage(long bannerId, [FromBody] UpsertImageBannerRequest request)
    {
        var banner = await _context.Banners.FirstOrDefaultAsync(b => b.BannerId == bannerId);
        if (banner == null)
        {
            return NotFound(new { success = false, message = "Không tìm thấy Banner." });
        }

        if (string.IsNullOrWhiteSpace(request.ImageUrl))
        {
            return BadRequest(new { success = false, message = "Đường dẫn ảnh Banner không được để trống." });
        }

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

        return Ok(new { success = true, message = "Đã thêm ảnh cho Banner.", imageBannerId = img.ImageBannerId });
    }

    [HttpPut("images/{imageBannerId:long}")]
    public async Task<ActionResult<object>> UpdateBannerImage(long imageBannerId, [FromBody] UpsertImageBannerRequest request)
    {
        var img = await _context.ImageBanners.FirstOrDefaultAsync(i => i.ImageBannerId == imageBannerId);
        if (img == null)
        {
            return NotFound(new { success = false, message = "Không tìm thấy ảnh Banner." });
        }

        if (!string.IsNullOrWhiteSpace(request.ImageUrl))
        {
            img.ImageUrl = request.ImageUrl.Trim();
        }
        img.MobileImageUrl = string.IsNullOrWhiteSpace(request.MobileImageUrl) ? null : request.MobileImageUrl.Trim();
        img.AltText = string.IsNullOrWhiteSpace(request.AltText) ? null : request.AltText.Trim();
        img.DisplayOrder = request.DisplayOrder;
        img.IsActive = request.IsActive;

        await _context.SaveChangesAsync();
        return Ok(new { success = true, message = "Đã cập nhật ảnh Banner." });
    }

    [HttpDelete("images/{imageBannerId:long}")]
    public async Task<ActionResult<object>> DeleteBannerImage(long imageBannerId)
    {
        var img = await _context.ImageBanners.FirstOrDefaultAsync(i => i.ImageBannerId == imageBannerId);
        if (img == null)
        {
            return NotFound(new { success = false, message = "Không tìm thấy ảnh Banner." });
        }

        _context.ImageBanners.Remove(img);
        await _context.SaveChangesAsync();
        return Ok(new { success = true, message = "Đã xóa ảnh Banner." });
    }

    private static DateTime? NormalizeUtc(DateTime? value)
    {
        if (!value.HasValue) return null;
        return value.Value.Kind == DateTimeKind.Unspecified
            ? DateTime.SpecifyKind(value.Value, DateTimeKind.Utc)
            : value.Value.ToUniversalTime();
    }
}
