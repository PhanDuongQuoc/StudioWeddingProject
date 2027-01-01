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
[Route("api/admin/portfolio")]
[Authorize(Roles = "ADMIN,STAFF,Admin,Staff")]
public class AdminPortfolioController : ControllerBase
{
    private readonly StudioWeddingDbContext _context;
    private readonly INotificationService _notificationService;

    public AdminPortfolioController(
        StudioWeddingDbContext context,
        INotificationService notificationService)
    {
        _context = context;
        _notificationService = notificationService;
    }

    // ==================== CATEGORIES ====================

    [HttpGet("categories")]
    public async Task<ActionResult<object>> GetCategories([FromQuery] string? search = null)
    {
        var query = _context.PortfolioCategories
            .Include(c => c.Albums)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(c => c.Name.ToLower().Contains(term) || c.Slug.ToLower().Contains(term));
        }

        var rows = await query
            .OrderBy(c => c.DisplayOrder)
            .ThenByDescending(c => c.CreatedAt)
            .ToListAsync();

        var items = rows.Select(c => new AdminPortfolioCategoryDto
        {
            CategoryId = c.CategoryId,
            Name = c.Name,
            Slug = c.Slug,
            Description = c.Description,
            IsActive = c.IsActive,
            DisplayOrder = c.DisplayOrder,
            AlbumCount = c.Albums.Count,
            CreatedAt = c.CreatedAt
        }).ToList();

        return Ok(new { success = true, message = "Thành công.", items });
    }

    [HttpPost("categories")]
    public async Task<ActionResult<object>> CreateCategory([FromBody] UpsertPortfolioCategoryRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return BadRequest(new { success = false, message = "Tên danh mục không được để trống." });
        }

        var baseSlug = GenerateSlug(string.IsNullOrWhiteSpace(request.Slug) ? request.Name : request.Slug);
        var slug = await EnsureUniqueCategorySlugAsync(baseSlug, null);

        var entity = new PortfolioCategory
        {
            Name = request.Name.Trim(),
            Slug = slug,
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            IsActive = request.IsActive,
            DisplayOrder = request.DisplayOrder,
            CreatedAt = DateTime.UtcNow
        };

        _context.PortfolioCategories.Add(entity);
        await _context.SaveChangesAsync();

        return Ok(new { success = true, message = "Đã tạo danh mục Album mới.", categoryId = entity.CategoryId });
    }

    [HttpPut("categories/{categoryId:long}")]
    public async Task<ActionResult<object>> UpdateCategory(long categoryId, [FromBody] UpsertPortfolioCategoryRequest request)
    {
        var entity = await _context.PortfolioCategories.FirstOrDefaultAsync(c => c.CategoryId == categoryId);
        if (entity == null)
        {
            return NotFound(new { success = false, message = "Không tìm thấy danh mục Album." });
        }

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return BadRequest(new { success = false, message = "Tên danh mục không được để trống." });
        }

        var baseSlug = GenerateSlug(string.IsNullOrWhiteSpace(request.Slug) ? request.Name : request.Slug);
        entity.Name = request.Name.Trim();
        entity.Slug = await EnsureUniqueCategorySlugAsync(baseSlug, categoryId);
        entity.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        entity.IsActive = request.IsActive;
        entity.DisplayOrder = request.DisplayOrder;

        await _context.SaveChangesAsync();
        return Ok(new { success = true, message = "Đã cập nhật danh mục Album." });
    }

    [HttpDelete("categories/{categoryId:long}")]
    public async Task<ActionResult<object>> DeleteCategory(long categoryId)
    {
        var entity = await _context.PortfolioCategories
            .Include(c => c.Albums)
            .FirstOrDefaultAsync(c => c.CategoryId == categoryId);

        if (entity == null)
        {
            return NotFound(new { success = false, message = "Không tìm thấy danh mục Album." });
        }

        if (entity.Albums.Count > 0)
        {
            return BadRequest(new
            {
                success = false,
                message = $"Danh mục đang chứa {entity.Albums.Count} album. Vui lòng chuyển hoặc xóa album trước."
            });
        }

        _context.PortfolioCategories.Remove(entity);
        await _context.SaveChangesAsync();
        return Ok(new { success = true, message = "Đã xóa danh mục Album." });
    }

    // ==================== ALBUMS ====================

    [HttpGet("albums")]
    public async Task<ActionResult<PagedAdminResponse<AdminAlbumDto>>> GetAlbums(
        [FromQuery] string? search = null,
        [FromQuery] long? categoryId = null,
        [FromQuery] string? status = "ALL",
        [FromQuery] string? sortBy = "displayOrder",
        [FromQuery] string? sortDir = "asc",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize <= 0 || pageSize > 50) pageSize = 10;

        var query = _context.Albums
            .Include(a => a.Category)
            .Include(a => a.Photos)
            .AsQueryable();

        if (categoryId.HasValue && categoryId.Value > 0)
        {
            query = query.Where(a => a.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(status) && status.ToUpper() != "ALL")
        {
            var st = status.Trim().ToUpper();
            if (st == "ACTIVE") query = query.Where(a => a.IsActive);
            else if (st == "HIDDEN") query = query.Where(a => !a.IsActive);
            else if (st == "FEATURED") query = query.Where(a => a.IsFeatured);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(a =>
                a.Title.ToLower().Contains(term) ||
                a.Slug.ToLower().Contains(term) ||
                a.Category.Name.ToLower().Contains(term));
        }

        var totalItems = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

        bool asc = string.Equals(sortDir, "asc", StringComparison.OrdinalIgnoreCase);
        query = (sortBy?.Trim().ToLower()) switch
        {
            "title" => asc ? query.OrderBy(a => a.Title) : query.OrderByDescending(a => a.Title),
            "categoryname" => asc ? query.OrderBy(a => a.Category.Name) : query.OrderByDescending(a => a.Category.Name),
            "photocount" => asc ? query.OrderBy(a => a.Photos.Count) : query.OrderByDescending(a => a.Photos.Count),
            "createdat" => asc ? query.OrderBy(a => a.CreatedAt) : query.OrderByDescending(a => a.CreatedAt),
            _ => asc
                ? query.OrderBy(a => a.DisplayOrder).ThenByDescending(a => a.CreatedAt)
                : query.OrderByDescending(a => a.DisplayOrder).ThenByDescending(a => a.CreatedAt)
        };

        var rows = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(new PagedAdminResponse<AdminAlbumDto>
        {
            Success = true,
            Message = "Thành công.",
            Items = rows.Select(a => new AdminAlbumDto
            {
                AlbumId = a.AlbumId,
                CategoryId = a.CategoryId,
                CategoryName = a.Category?.Name ?? "Chưa phân loại",
                Title = a.Title,
                Slug = a.Slug,
                Description = a.Description,
                CoverImageUrl = a.CoverImageUrl,
                IsFeatured = a.IsFeatured,
                IsActive = a.IsActive,
                DisplayOrder = a.DisplayOrder,
                PhotoCount = a.Photos.Count,
                CreatedAt = a.CreatedAt,
                UpdatedAt = a.UpdatedAt
            }).ToList(),
            TotalItems = totalItems,
            Page = page,
            PageSize = pageSize,
            TotalPages = totalPages
        });
    }

    [HttpPost("albums")]
    public async Task<ActionResult<object>> CreateAlbum([FromBody] UpsertAlbumRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return BadRequest(new { success = false, message = "Tiêu đề Album không được để trống." });
        }

        var categoryExists = await _context.PortfolioCategories.AnyAsync(c => c.CategoryId == request.CategoryId);
        if (!categoryExists)
        {
            return BadRequest(new { success = false, message = "Vui lòng chọn Danh mục Album hợp lệ." });
        }

        var baseSlug = GenerateSlug(string.IsNullOrWhiteSpace(request.Slug) ? request.Title : request.Slug);
        var slug = await EnsureUniqueAlbumSlugAsync(baseSlug, null);
        var now = DateTime.UtcNow;

        var album = new Album
        {
            CategoryId = request.CategoryId,
            Title = request.Title.Trim(),
            Slug = slug,
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            CoverImageUrl = string.IsNullOrWhiteSpace(request.CoverImageUrl) ? null : request.CoverImageUrl.Trim(),
            IsFeatured = request.IsFeatured,
            IsActive = request.IsActive,
            DisplayOrder = request.DisplayOrder,
            CreatedAt = now,
            UpdatedAt = now
        };

        _context.Albums.Add(album);
        await _context.SaveChangesAsync();

        if (album.IsActive)
        {
            await _notificationService.PublishAsync(new PublishNotificationRequest
            {
                EventType = "ALBUM",
                ActionType = "CREATED",
                Title = $"Album ảnh cưới mới: {album.Title}",
                Message = !string.IsNullOrWhiteSpace(album.Description)
                    ? album.Description
                    : "Bộ ảnh cưới mới vừa được đăng tải trên thư viện Hỷ Sự Studio.",
                ThumbnailUrl = album.CoverImageUrl,
                LinkUrl = $"/album/{album.Slug}",
                EntityId = album.AlbumId,
                CreatedBy = TryGetCurrentUserId()
            });
        }

        return Ok(new { success = true, message = "Đã tạo Album mới thành công.", albumId = album.AlbumId });
    }

    [HttpPut("albums/{albumId:long}")]
    public async Task<ActionResult<object>> UpdateAlbum(long albumId, [FromBody] UpsertAlbumRequest request)
    {
        var album = await _context.Albums.FirstOrDefaultAsync(a => a.AlbumId == albumId);
        if (album == null)
        {
            return NotFound(new { success = false, message = "Không tìm thấy Album." });
        }

        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return BadRequest(new { success = false, message = "Tiêu đề Album không được để trống." });
        }

        var categoryExists = await _context.PortfolioCategories.AnyAsync(c => c.CategoryId == request.CategoryId);
        if (!categoryExists)
        {
            return BadRequest(new { success = false, message = "Danh mục Album không hợp lệ." });
        }

        var baseSlug = GenerateSlug(string.IsNullOrWhiteSpace(request.Slug) ? request.Title : request.Slug);

        album.CategoryId = request.CategoryId;
        album.Title = request.Title.Trim();
        album.Slug = await EnsureUniqueAlbumSlugAsync(baseSlug, albumId);
        album.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        album.CoverImageUrl = string.IsNullOrWhiteSpace(request.CoverImageUrl) ? null : request.CoverImageUrl.Trim();
        album.IsFeatured = request.IsFeatured;
        album.IsActive = request.IsActive;
        album.DisplayOrder = request.DisplayOrder;
        album.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        if (album.IsActive)
        {
            await _notificationService.PublishAsync(new PublishNotificationRequest
            {
                EventType = "ALBUM",
                ActionType = "UPDATED",
                Title = $"Cập nhật album: {album.Title}",
                Message = !string.IsNullOrWhiteSpace(album.Description)
                    ? album.Description
                    : "Album ảnh cưới vừa được cập nhật thêm hình ảnh và thông tin mới.",
                ThumbnailUrl = album.CoverImageUrl,
                LinkUrl = $"/album/{album.Slug}",
                EntityId = album.AlbumId,
                CreatedBy = TryGetCurrentUserId()
            });
        }

        return Ok(new { success = true, message = "Đã cập nhật Album." });
    }

    [HttpDelete("albums/{albumId:long}")]
    public async Task<ActionResult<object>> DeleteAlbum(long albumId)
    {
        var album = await _context.Albums
            .Include(a => a.Photos)
            .FirstOrDefaultAsync(a => a.AlbumId == albumId);

        if (album == null)
        {
            return NotFound(new { success = false, message = "Không tìm thấy Album." });
        }

        if (album.Photos.Count > 0)
        {
            _context.Photos.RemoveRange(album.Photos);
        }

        _context.Albums.Remove(album);
        await _context.SaveChangesAsync();
        return Ok(new { success = true, message = "Đã xóa Album và toàn bộ hình ảnh bên trong." });
    }

    // ==================== PHOTOS IN ALBUM ====================

    [HttpGet("albums/{albumId:long}/photos")]
    public async Task<ActionResult<object>> GetAlbumPhotos(long albumId)
    {
        var exists = await _context.Albums.AnyAsync(a => a.AlbumId == albumId);
        if (!exists)
        {
            return NotFound(new { success = false, message = "Không tìm thấy Album." });
        }

        var photos = await _context.Photos
            .Where(p => p.AlbumId == albumId)
            .OrderBy(p => p.DisplayOrder)
            .ThenBy(p => p.PhotoId)
            .Select(p => new AdminPhotoDto
            {
                PhotoId = p.PhotoId,
                AlbumId = p.AlbumId,
                ImageUrl = p.ImageUrl,
                ThumbnailUrl = p.ThumbnailUrl,
                Caption = p.Caption,
                DisplayOrder = p.DisplayOrder,
                IsActive = p.IsActive,
                CreatedAt = p.CreatedAt
            })
            .ToListAsync();

        return Ok(new { success = true, message = "Thành công.", items = photos });
    }

    [HttpPost("albums/{albumId:long}/photos")]
    public async Task<ActionResult<object>> AddPhotoToAlbum(long albumId, [FromBody] CreatePhotoRequest request)
    {
        var album = await _context.Albums.FirstOrDefaultAsync(a => a.AlbumId == albumId);
        if (album == null)
        {
            return NotFound(new { success = false, message = "Không tìm thấy Album." });
        }

        if (string.IsNullOrWhiteSpace(request.ImageUrl))
        {
            return BadRequest(new { success = false, message = "Đường dẫn ảnh không được để trống." });
        }

        var maxOrder = await _context.Photos
            .Where(p => p.AlbumId == albumId)
            .Select(p => (int?)p.DisplayOrder)
            .MaxAsync() ?? 0;

        var photo = new Photo
        {
            AlbumId = albumId,
            ImageUrl = request.ImageUrl.Trim(),
            ThumbnailUrl = string.IsNullOrWhiteSpace(request.ThumbnailUrl) ? request.ImageUrl.Trim() : request.ThumbnailUrl.Trim(),
            Caption = string.IsNullOrWhiteSpace(request.Caption) ? null : request.Caption.Trim(),
            DisplayOrder = request.DisplayOrder > 0 ? request.DisplayOrder : maxOrder + 1,
            IsActive = request.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        _context.Photos.Add(photo);

        if (string.IsNullOrWhiteSpace(album.CoverImageUrl))
        {
            album.CoverImageUrl = photo.ImageUrl;
            album.UpdatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
        return Ok(new { success = true, message = "Đã thêm hình ảnh vào Album.", photoId = photo.PhotoId });
    }

    [HttpPost("albums/{albumId:long}/photos/bulk")]
    public async Task<ActionResult<object>> BulkAddPhotosToAlbum(long albumId, [FromBody] BulkCreatePhotosRequest request)
    {
        var album = await _context.Albums.FirstOrDefaultAsync(a => a.AlbumId == albumId);
        if (album == null)
        {
            return NotFound(new { success = false, message = "Không tìm thấy Album." });
        }

        var validPhotos = request.Photos?
            .Where(p => !string.IsNullOrWhiteSpace(p.ImageUrl))
            .ToList() ?? new List<CreatePhotoRequest>();

        if (validPhotos.Count == 0)
        {
            return BadRequest(new { success = false, message = "Danh sách ảnh tải lên đang trống." });
        }

        var maxOrder = await _context.Photos
            .Where(p => p.AlbumId == albumId)
            .Select(p => (int?)p.DisplayOrder)
            .MaxAsync() ?? 0;

        var now = DateTime.UtcNow;
        var created = new List<Photo>();

        foreach (var item in validPhotos)
        {
            maxOrder++;
            created.Add(new Photo
            {
                AlbumId = albumId,
                ImageUrl = item.ImageUrl.Trim(),
                ThumbnailUrl = string.IsNullOrWhiteSpace(item.ThumbnailUrl) ? item.ImageUrl.Trim() : item.ThumbnailUrl.Trim(),
                Caption = string.IsNullOrWhiteSpace(item.Caption) ? null : item.Caption.Trim(),
                DisplayOrder = item.DisplayOrder > 0 ? item.DisplayOrder : maxOrder,
                IsActive = item.IsActive,
                CreatedAt = now
            });
        }

        _context.Photos.AddRange(created);

        if (string.IsNullOrWhiteSpace(album.CoverImageUrl) && created.Count > 0)
        {
            album.CoverImageUrl = created[0].ImageUrl;
        }
        album.UpdatedAt = now;

        await _context.SaveChangesAsync();
        return Ok(new { success = true, message = $"Đã thêm {created.Count} ảnh vào Album." });
    }

    [HttpPut("photos/{photoId:long}")]
    public async Task<ActionResult<object>> UpdatePhoto(long photoId, [FromBody] UpdatePhotoRequest request)
    {
        var photo = await _context.Photos.FirstOrDefaultAsync(p => p.PhotoId == photoId);
        if (photo == null)
        {
            return NotFound(new { success = false, message = "Không tìm thấy hình ảnh." });
        }

        if (!string.IsNullOrWhiteSpace(request.ImageUrl))
        {
            photo.ImageUrl = request.ImageUrl.Trim();
        }
        if (!string.IsNullOrWhiteSpace(request.ThumbnailUrl))
        {
            photo.ThumbnailUrl = request.ThumbnailUrl.Trim();
        }
        photo.Caption = string.IsNullOrWhiteSpace(request.Caption) ? null : request.Caption.Trim();
        photo.DisplayOrder = request.DisplayOrder;
        photo.IsActive = request.IsActive;

        await _context.SaveChangesAsync();
        return Ok(new { success = true, message = "Đã cập nhật thông tin hình ảnh." });
    }

    [HttpDelete("photos/{photoId:long}")]
    public async Task<ActionResult<object>> DeletePhoto(long photoId)
    {
        var photo = await _context.Photos.FirstOrDefaultAsync(p => p.PhotoId == photoId);
        if (photo == null)
        {
            return NotFound(new { success = false, message = "Không tìm thấy hình ảnh." });
        }

        _context.Photos.Remove(photo);
        await _context.SaveChangesAsync();
        return Ok(new { success = true, message = "Đã xóa hình ảnh khỏi Album." });
    }

    [HttpPut("albums/{albumId:long}/cover/{photoId:long}")]
    public async Task<ActionResult<object>> SetAlbumCoverFromPhoto(long albumId, long photoId)
    {
        var album = await _context.Albums.FirstOrDefaultAsync(a => a.AlbumId == albumId);
        var photo = await _context.Photos.FirstOrDefaultAsync(p => p.PhotoId == photoId && p.AlbumId == albumId);
        if (album == null || photo == null)
        {
            return NotFound(new { success = false, message = "Không tìm thấy Album hoặc hình ảnh tương ứng." });
        }

        album.CoverImageUrl = photo.ImageUrl;
        album.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return Ok(new { success = true, message = "Đã đặt ảnh làm ảnh bìa Album.", coverImageUrl = album.CoverImageUrl });
    }

    // ==================== HELPERS ====================

    private Guid? TryGetCurrentUserId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(raw, out var id) ? id : null;
    }

    private async Task<string> EnsureUniqueCategorySlugAsync(string baseSlug, long? excludeId)
    {
        var candidate = baseSlug;
        int suffix = 2;
        while (await _context.PortfolioCategories.AnyAsync(c => c.Slug == candidate && (!excludeId.HasValue || c.CategoryId != excludeId.Value)))
        {
            candidate = $"{baseSlug}-{suffix++}";
        }
        return candidate;
    }

    private async Task<string> EnsureUniqueAlbumSlugAsync(string baseSlug, long? excludeId)
    {
        var candidate = baseSlug;
        int suffix = 2;
        while (await _context.Albums.AnyAsync(a => a.Slug == candidate && (!excludeId.HasValue || a.AlbumId != excludeId.Value)))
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
