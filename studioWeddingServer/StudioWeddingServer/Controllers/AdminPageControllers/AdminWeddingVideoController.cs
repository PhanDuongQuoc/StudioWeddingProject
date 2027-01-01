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
[Route("api/admin/videos")]
[Authorize(Roles = "ADMIN,STAFF,Admin,Staff")]
public class AdminWeddingVideoController : ControllerBase
{
    private readonly StudioWeddingDbContext _context;
    private readonly INotificationService _notificationService;

    public AdminWeddingVideoController(
        StudioWeddingDbContext context,
        INotificationService notificationService)
    {
        _context = context;
        _notificationService = notificationService;
    }

    // ==================== WEDDING VIDEOS CRUD ====================

    [HttpGet]
    public async Task<ActionResult<PagedAdminResponse<AdminWeddingVideoRowDto>>> GetVideos(
        [FromQuery] string? search = null,
        [FromQuery] long? categoryId = null,
        [FromQuery] string? source = "ALL",
        [FromQuery] string? status = "ALL",
        [FromQuery] string? sortBy = "displayOrder",
        [FromQuery] string? sortDir = "asc",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize <= 0 || pageSize > 50) pageSize = 10;

        var query = _context.WeddingVideos
            .AsNoTracking()
            .Include(v => v.Category)
            .Include(v => v.Album)
            .AsQueryable();

        if (categoryId.HasValue && categoryId.Value > 0)
        {
            query = query.Where(v => v.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(source) && !source.Equals("ALL", StringComparison.OrdinalIgnoreCase))
        {
            var srcUpper = source.Trim().ToUpper();
            query = query.Where(v => v.VideoSource.ToUpper() == srcUpper);
        }

        if (!string.IsNullOrWhiteSpace(status) && !status.Equals("ALL", StringComparison.OrdinalIgnoreCase))
        {
            var st = status.Trim().ToUpper();
            if (st == "ACTIVE") query = query.Where(v => v.IsActive);
            else if (st == "HIDDEN") query = query.Where(v => !v.IsActive);
            else if (st == "FEATURED") query = query.Where(v => v.IsFeatured);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(v =>
                v.Title.ToLower().Contains(term) ||
                v.Slug.ToLower().Contains(term) ||
                (v.CoupleName != null && v.CoupleName.ToLower().Contains(term)) ||
                (v.Location != null && v.Location.ToLower().Contains(term)) ||
                v.Category.Name.ToLower().Contains(term));
        }

        var totalItems = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

        bool asc = !string.Equals(sortDir, "desc", StringComparison.OrdinalIgnoreCase);
        query = (sortBy?.Trim().ToLower()) switch
        {
            "title" => asc ? query.OrderBy(v => v.Title) : query.OrderByDescending(v => v.Title),
            "categoryname" => asc ? query.OrderBy(v => v.Category.Name) : query.OrderByDescending(v => v.Category.Name),
            "viewcount" => asc ? query.OrderBy(v => v.ViewCount) : query.OrderByDescending(v => v.ViewCount),
            "durationseconds" => asc ? query.OrderBy(v => v.DurationSeconds) : query.OrderByDescending(v => v.DurationSeconds),
            "createdat" => asc ? query.OrderBy(v => v.CreatedAt) : query.OrderByDescending(v => v.CreatedAt),
            _ => asc
                ? query.OrderBy(v => v.DisplayOrder).ThenByDescending(v => v.CreatedAt)
                : query.OrderByDescending(v => v.DisplayOrder).ThenByDescending(v => v.CreatedAt)
        };

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(v => new AdminWeddingVideoRowDto
            {
                VideoId = v.VideoId,
                CategoryId = v.CategoryId,
                CategoryName = v.Category.Name,
                AlbumId = v.AlbumId,
                AlbumTitle = v.Album != null ? v.Album.Title : null,
                Title = v.Title,
                Slug = v.Slug,
                CoupleName = v.CoupleName,
                Location = v.Location,
                ShootDate = v.ShootDate,
                Description = v.Description,
                VideoSource = v.VideoSource,
                VideoUrl = v.VideoUrl,
                EmbedId = v.EmbedId,
                ThumbnailUrl = v.ThumbnailUrl,
                DurationSeconds = v.DurationSeconds,
                ViewCount = v.ViewCount,
                IsFeatured = v.IsFeatured,
                IsActive = v.IsActive,
                DisplayOrder = v.DisplayOrder,
                CreatedAt = v.CreatedAt,
                UpdatedAt = v.UpdatedAt
            })
            .ToListAsync();

        return Ok(new PagedAdminResponse<AdminWeddingVideoRowDto>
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

    [HttpPost]
    public async Task<IActionResult> CreateVideo([FromBody] SaveWeddingVideoRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            return BadRequest(new { success = false, message = "Vui lòng nhập tiêu đề video cưới." });

        if (string.IsNullOrWhiteSpace(request.VideoUrl))
            return BadRequest(new { success = false, message = "Vui lòng nhập đường dẫn video (YouTube, Vimeo hoặc MP4)." });

        var catExists = await _context.VideoCategories.AnyAsync(c => c.CategoryId == request.CategoryId);
        if (!catExists)
            return BadRequest(new { success = false, message = "Danh mục video không tồn tại." });

        if (request.AlbumId.HasValue)
        {
            var albumExists = await _context.Albums.AnyAsync(a => a.AlbumId == request.AlbumId.Value);
            if (!albumExists)
                return BadRequest(new { success = false, message = "Album liên kết không tồn tại." });
        }

        var source = NormalizeSource(request.VideoSource);
        var url = request.VideoUrl.Trim();
        var embedId = string.IsNullOrWhiteSpace(request.EmbedId)
            ? ExtractEmbedId(source, url)
            : request.EmbedId.Trim();

        var thumbnailUrl = string.IsNullOrWhiteSpace(request.ThumbnailUrl)
            ? BuildDefaultThumbnail(source, embedId)
            : request.ThumbnailUrl.Trim();

        var baseSlug = GenerateSlug(string.IsNullOrWhiteSpace(request.Slug) ? request.Title : request.Slug);
        var slug = await EnsureUniqueVideoSlugAsync(baseSlug, null);

        var now = DateTime.UtcNow;
        var entity = new WeddingVideo
        {
            CategoryId = request.CategoryId,
            AlbumId = request.AlbumId,
            Title = request.Title.Trim(),
            Slug = slug,
            CoupleName = string.IsNullOrWhiteSpace(request.CoupleName) ? null : request.CoupleName.Trim(),
            Location = string.IsNullOrWhiteSpace(request.Location) ? null : request.Location.Trim(),
            ShootDate = request.ShootDate,
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            VideoSource = source,
            VideoUrl = url,
            EmbedId = embedId,
            ThumbnailUrl = thumbnailUrl,
            DurationSeconds = Math.Max(0, request.DurationSeconds),
            ViewCount = 0,
            IsFeatured = request.IsFeatured,
            IsActive = request.IsActive,
            DisplayOrder = request.DisplayOrder,
            CreatedAt = now,
            UpdatedAt = now
        };

        _context.WeddingVideos.Add(entity);
        await _context.SaveChangesAsync();

        if (entity.IsActive)
        {
            var subtitle = !string.IsNullOrWhiteSpace(entity.CoupleName)
                ? $"Thước phim mới của {entity.CoupleName} vừa ra mắt tại Hỷ Sự Studio."
                : !string.IsNullOrWhiteSpace(entity.Description)
                    ? entity.Description
                    : "Khám phá thước phim cưới mới nhất vừa được đăng tải tại Hỷ Sự Studio.";

            await _notificationService.PublishAsync(new PublishNotificationRequest
            {
                EventType = "VIDEO",
                ActionType = "CREATED",
                Title = $"Video cưới mới: {entity.Title}",
                Message = subtitle,
                ThumbnailUrl = entity.ThumbnailUrl,
                LinkUrl = $"/video-cuoi/{entity.Slug}",
                EntityId = entity.VideoId,
                CreatedBy = TryGetCurrentUserId()
            });
        }

        return Ok(new { success = true, message = "Đã thêm video cưới mới.", videoId = entity.VideoId, slug = entity.Slug });
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> UpdateVideo(long id, [FromBody] SaveWeddingVideoRequest request)
    {
        var entity = await _context.WeddingVideos.FirstOrDefaultAsync(v => v.VideoId == id);
        if (entity == null)
            return NotFound(new { success = false, message = "Không tìm thấy video cưới." });

        if (string.IsNullOrWhiteSpace(request.Title))
            return BadRequest(new { success = false, message = "Vui lòng nhập tiêu đề video cưới." });

        if (string.IsNullOrWhiteSpace(request.VideoUrl))
            return BadRequest(new { success = false, message = "Vui lòng nhập đường dẫn video." });

        var catExists = await _context.VideoCategories.AnyAsync(c => c.CategoryId == request.CategoryId);
        if (!catExists)
            return BadRequest(new { success = false, message = "Danh mục video không tồn tại." });

        if (request.AlbumId.HasValue)
        {
            var albumExists = await _context.Albums.AnyAsync(a => a.AlbumId == request.AlbumId.Value);
            if (!albumExists)
                return BadRequest(new { success = false, message = "Album liên kết không tồn tại." });
        }

        var source = NormalizeSource(request.VideoSource);
        var url = request.VideoUrl.Trim();
        var embedId = string.IsNullOrWhiteSpace(request.EmbedId)
            ? ExtractEmbedId(source, url)
            : request.EmbedId.Trim();

        var thumbnailUrl = string.IsNullOrWhiteSpace(request.ThumbnailUrl)
            ? BuildDefaultThumbnail(source, embedId)
            : request.ThumbnailUrl.Trim();

        var baseSlug = GenerateSlug(string.IsNullOrWhiteSpace(request.Slug) ? request.Title : request.Slug);
        var slug = await EnsureUniqueVideoSlugAsync(baseSlug, id);

        entity.CategoryId = request.CategoryId;
        entity.AlbumId = request.AlbumId;
        entity.Title = request.Title.Trim();
        entity.Slug = slug;
        entity.CoupleName = string.IsNullOrWhiteSpace(request.CoupleName) ? null : request.CoupleName.Trim();
        entity.Location = string.IsNullOrWhiteSpace(request.Location) ? null : request.Location.Trim();
        entity.ShootDate = request.ShootDate;
        entity.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        entity.VideoSource = source;
        entity.VideoUrl = url;
        entity.EmbedId = embedId;
        entity.ThumbnailUrl = thumbnailUrl;
        entity.DurationSeconds = Math.Max(0, request.DurationSeconds);
        entity.IsFeatured = request.IsFeatured;
        entity.IsActive = request.IsActive;
        entity.DisplayOrder = request.DisplayOrder;
        entity.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        if (entity.IsActive)
        {
            await _notificationService.PublishAsync(new PublishNotificationRequest
            {
                EventType = "VIDEO",
                ActionType = "UPDATED",
                Title = $"Cập nhật video cưới: {entity.Title}",
                Message = !string.IsNullOrWhiteSpace(entity.Description)
                    ? entity.Description
                    : "Video cưới vừa được cập nhật thông tin và chất lượng hiển thị mới.",
                ThumbnailUrl = entity.ThumbnailUrl,
                LinkUrl = $"/video-cuoi/{entity.Slug}",
                EntityId = entity.VideoId,
                CreatedBy = TryGetCurrentUserId()
            });
        }

        return Ok(new { success = true, message = "Đã cập nhật video cưới." });
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> DeleteVideo(long id)
    {
        var entity = await _context.WeddingVideos.FirstOrDefaultAsync(v => v.VideoId == id);
        if (entity == null)
            return NotFound(new { success = false, message = "Không tìm thấy video cưới." });

        _context.WeddingVideos.Remove(entity);
        await _context.SaveChangesAsync();

        return Ok(new { success = true, message = "Đã xóa video cưới." });
    }

    // ==================== VIDEO CATEGORIES CRUD ====================

    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories()
    {
        var items = await _context.VideoCategories
            .AsNoTracking()
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.CategoryId)
            .Select(c => new AdminVideoCategoryRowDto
            {
                CategoryId = c.CategoryId,
                Name = c.Name,
                Slug = c.Slug,
                Description = c.Description,
                IsActive = c.IsActive,
                DisplayOrder = c.DisplayOrder,
                VideoCount = c.WeddingVideos.Count,
                CreatedAt = c.CreatedAt
            })
            .ToListAsync();

        return Ok(new { success = true, items });
    }

    [HttpPost("categories")]
    public async Task<IActionResult> CreateCategory([FromBody] SaveVideoCategoryRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest(new { success = false, message = "Vui lòng nhập tên danh mục video." });

        var baseSlug = GenerateSlug(string.IsNullOrWhiteSpace(request.Slug) ? request.Name : request.Slug);
        var slug = await EnsureUniqueCategorySlugAsync(baseSlug, null);

        var entity = new VideoCategory
        {
            Name = request.Name.Trim(),
            Slug = slug,
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            IsActive = request.IsActive,
            DisplayOrder = request.DisplayOrder,
            CreatedAt = DateTime.UtcNow
        };

        _context.VideoCategories.Add(entity);
        await _context.SaveChangesAsync();

        return Ok(new { success = true, message = "Đã thêm danh mục video.", categoryId = entity.CategoryId });
    }

    [HttpPut("categories/{id:long}")]
    public async Task<IActionResult> UpdateCategory(long id, [FromBody] SaveVideoCategoryRequest request)
    {
        var entity = await _context.VideoCategories.FirstOrDefaultAsync(c => c.CategoryId == id);
        if (entity == null)
            return NotFound(new { success = false, message = "Không tìm thấy danh mục video." });

        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest(new { success = false, message = "Vui lòng nhập tên danh mục video." });

        var baseSlug = GenerateSlug(string.IsNullOrWhiteSpace(request.Slug) ? request.Name : request.Slug);
        var slug = await EnsureUniqueCategorySlugAsync(baseSlug, id);

        entity.Name = request.Name.Trim();
        entity.Slug = slug;
        entity.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        entity.IsActive = request.IsActive;
        entity.DisplayOrder = request.DisplayOrder;

        await _context.SaveChangesAsync();

        return Ok(new { success = true, message = "Đã cập nhật danh mục video." });
    }

    [HttpDelete("categories/{id:long}")]
    public async Task<IActionResult> DeleteCategory(long id)
    {
        var entity = await _context.VideoCategories
            .Include(c => c.WeddingVideos)
            .FirstOrDefaultAsync(c => c.CategoryId == id);

        if (entity == null)
            return NotFound(new { success = false, message = "Không tìm thấy danh mục video." });

        if (entity.WeddingVideos.Count > 0)
        {
            return BadRequest(new
            {
                success = false,
                message = $"Không thể xóa danh mục đang có {entity.WeddingVideos.Count} video. Hãy chuyển hoặc xóa video trước."
            });
        }

        _context.VideoCategories.Remove(entity);
        await _context.SaveChangesAsync();

        return Ok(new { success = true, message = "Đã xóa danh mục video." });
    }

    // ==================== ALBUM OPTIONS FOR LINKING ====================

    [HttpGet("album-options")]
    public async Task<IActionResult> GetAlbumOptions()
    {
        var items = await _context.Albums
            .AsNoTracking()
            .OrderBy(a => a.DisplayOrder)
            .ThenByDescending(a => a.CreatedAt)
            .Select(a => new AdminAlbumOptionDto
            {
                AlbumId = a.AlbumId,
                Title = a.Title,
                Slug = a.Slug
            })
            .ToListAsync();

        return Ok(new { success = true, items });
    }

    // ==================== HELPERS ====================

    private Guid? TryGetCurrentUserId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(raw, out var id) ? id : null;
    }

    private static string NormalizeSource(string? source)
    {
        var upper = (source ?? "YOUTUBE").Trim().ToUpperInvariant();
        return upper is "YOUTUBE" or "VIMEO" or "UPLOAD" ? upper : "YOUTUBE";
    }

    private static string? ExtractEmbedId(string source, string url)
    {
        if (source == "YOUTUBE")
        {
            var match = Regex.Match(
                url,
                @"(?:youtube\.com/(?:watch\?v=|embed/|shorts/)|youtu\.be/)([A-Za-z0-9_-]{11})",
                RegexOptions.IgnoreCase);
            return match.Success ? match.Groups[1].Value : null;
        }

        if (source == "VIMEO")
        {
            var match = Regex.Match(url, @"vimeo\.com/(?:video/)?(\d+)", RegexOptions.IgnoreCase);
            return match.Success ? match.Groups[1].Value : null;
        }

        return null;
    }

    private static string? BuildDefaultThumbnail(string source, string? embedId)
    {
        if (source == "YOUTUBE" && !string.IsNullOrWhiteSpace(embedId))
        {
            return $"https://img.youtube.com/vi/{embedId}/hqdefault.jpg";
        }
        return null;
    }

    private async Task<string> EnsureUniqueVideoSlugAsync(string baseSlug, long? excludeId)
    {
        var slug = baseSlug;
        int suffix = 2;
        while (await _context.WeddingVideos.AnyAsync(v =>
            v.Slug.ToLower() == slug && (!excludeId.HasValue || v.VideoId != excludeId.Value)))
        {
            slug = $"{baseSlug}-{suffix}";
            suffix++;
        }
        return slug;
    }

    private async Task<string> EnsureUniqueCategorySlugAsync(string baseSlug, long? excludeId)
    {
        var slug = baseSlug;
        int suffix = 2;
        while (await _context.VideoCategories.AnyAsync(c =>
            c.Slug.ToLower() == slug && (!excludeId.HasValue || c.CategoryId != excludeId.Value)))
        {
            slug = $"{baseSlug}-{suffix}";
            suffix++;
        }
        return slug;
    }

    private static string GenerateSlug(string input)
    {
        var str = input.Trim().ToLowerInvariant()
            .Replace('đ', 'd');

        var normalized = str.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (var ch in normalized)
        {
            var category = CharUnicodeInfo.GetUnicodeCategory(ch);
            if (category != UnicodeCategory.NonSpacingMark)
            {
                sb.Append(ch);
            }
        }

        var cleaned = Regex.Replace(sb.ToString().Normalize(NormalizationForm.FormC), @"[^a-z0-9]+", "-");
        cleaned = cleaned.Trim('-');
        return string.IsNullOrWhiteSpace(cleaned) ? $"video-{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}" : cleaned;
    }
}
