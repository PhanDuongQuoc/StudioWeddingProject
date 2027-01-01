using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudioWeddingServer.DTOs.AdminPageDTOs;
using StudioWeddingServer.DTOs.NotificationDTOs;
using StudioWeddingServer.Models;
using StudioWeddingServer.Services.NotificationServices;

namespace StudioWeddingServer.Controllers.AdminPageControllers;

[ApiController]
[Route("api/admin/wedding-templates")]
[Authorize(Roles = "ADMIN,STAFF,Admin,Staff")]
public class AdminWeddingTemplateController : ControllerBase
{
    private readonly StudioWeddingDbContext _context;
    private readonly INotificationService _notificationService;

    public AdminWeddingTemplateController(
        StudioWeddingDbContext context,
        INotificationService notificationService)
    {
        _context = context;
        _notificationService = notificationService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedAdminResponse<AdminWeddingTemplateRowDto>>> GetTemplates(
        [FromQuery] string? search = null,
        [FromQuery] string? status = "ALL",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize <= 0 || pageSize > 50) pageSize = 10;

        var query = _context.WeddingTemplates
            .AsNoTracking()
            .Include(t => t.CoupleWeddings)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(t =>
                t.Name.ToLower().Contains(term) ||
                t.TemplateKey.ToLower().Contains(term) ||
                t.Category.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(status) && !status.Equals("ALL", StringComparison.OrdinalIgnoreCase))
        {
            var st = status.Trim().ToUpper();
            if (st == "ACTIVE") query = query.Where(t => t.IsActive);
            else if (st == "INACTIVE") query = query.Where(t => !t.IsActive);
        }

        var totalItems = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

        var rows = await query
            .OrderBy(t => t.DisplayOrder)
            .ThenBy(t => t.TemplateId)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new AdminWeddingTemplateRowDto
            {
                TemplateId = t.TemplateId,
                Name = t.Name,
                TemplateKey = t.TemplateKey,
                Category = t.Category,
                Description = t.Description,
                PreviewImageUrl = t.PreviewImageUrl,
                Price = t.Price,
                IsFreeWithVip = t.IsFreeWithVip,
                IsFeatured = t.IsFeatured,
                IsActive = t.IsActive,
                DisplayOrder = t.DisplayOrder,
                DefaultConfigJson = t.DefaultConfigJson,
                UsageCount = t.CoupleWeddings.Count,
                CreatedAt = t.CreatedAt,
                UpdatedAt = t.UpdatedAt
            })
            .ToListAsync();

        return Ok(new PagedAdminResponse<AdminWeddingTemplateRowDto>
        {
            Success = true,
            Message = "Thành công.",
            Items = rows,
            TotalItems = totalItems,
            Page = page,
            PageSize = pageSize,
            TotalPages = totalPages
        });
    }

    [HttpPost]
    public async Task<IActionResult> CreateTemplate([FromBody] UpsertAdminWeddingTemplateRequest request)
    {
        var name = request.Name?.Trim() ?? string.Empty;
        var key = request.TemplateKey?.Trim().ToLowerInvariant() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(key))
            return BadRequest(new { success = false, message = "Vui lòng nhập Tên mẫu và Mã templateKey." });

        var duplicate = await _context.WeddingTemplates.AsNoTracking().AnyAsync(t => t.TemplateKey.ToLower() == key);
        if (duplicate)
            return BadRequest(new { success = false, message = $"Mã templateKey '{key}' đã tồn tại." });

        var now = DateTime.UtcNow;
        var entity = new WeddingTemplate
        {
            Name = name,
            TemplateKey = key,
            Category = string.IsNullOrWhiteSpace(request.Category) ? "Vintage Sài Gòn" : request.Category.Trim(),
            Description = request.Description?.Trim(),
            PreviewImageUrl = request.PreviewImageUrl?.Trim(),
            Price = Math.Max(0, request.Price),
            IsFreeWithVip = request.IsFreeWithVip,
            IsFeatured = request.IsFeatured,
            IsActive = request.IsActive,
            DisplayOrder = request.DisplayOrder,
            DefaultConfigJson = NormalizeJson(request.DefaultConfigJson),
            CreatedAt = now,
            UpdatedAt = now
        };

        _context.WeddingTemplates.Add(entity);
        await _context.SaveChangesAsync();

        if (entity.IsActive)
        {
            await _notificationService.PublishAsync(new PublishNotificationRequest
            {
                EventType = "WEDDING_TEMPLATE",
                ActionType = "CREATED",
                Title = $"Mẫu thiệp cưới mới: {entity.Name}",
                Message = !string.IsNullOrWhiteSpace(entity.Description)
                    ? entity.Description
                    : $"Phong cách {entity.Category} vừa ra mắt — Trải nghiệm thiết kế thiệp online ngay.",
                ThumbnailUrl = entity.PreviewImageUrl,
                LinkUrl = "/mau-thiep-cuoi",
                EntityId = entity.TemplateId,
                CreatedBy = TryGetCurrentUserId()
            });
        }

        return Ok(new { success = true, message = "Đã tạo mẫu thiệp cưới mới.", templateId = entity.TemplateId });
    }

    [HttpPut("{templateId:long}")]
    public async Task<IActionResult> UpdateTemplate(long templateId, [FromBody] UpsertAdminWeddingTemplateRequest request)
    {
        var entity = await _context.WeddingTemplates.FirstOrDefaultAsync(t => t.TemplateId == templateId);
        if (entity == null)
            return NotFound(new { success = false, message = "Không tìm thấy mẫu thiệp cưới." });

        var name = request.Name?.Trim() ?? string.Empty;
        var key = request.TemplateKey?.Trim().ToLowerInvariant() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(key))
            return BadRequest(new { success = false, message = "Tên mẫu và Mã templateKey không được để trống." });

        var duplicate = await _context.WeddingTemplates
            .AsNoTracking()
            .AnyAsync(t => t.TemplateKey.ToLower() == key && t.TemplateId != templateId);
        if (duplicate)
            return BadRequest(new { success = false, message = $"Mã templateKey '{key}' đã tồn tại." });

        entity.Name = name;
        entity.TemplateKey = key;
        entity.Category = string.IsNullOrWhiteSpace(request.Category) ? entity.Category : request.Category.Trim();
        entity.Description = request.Description?.Trim();
        entity.PreviewImageUrl = request.PreviewImageUrl?.Trim();
        entity.Price = Math.Max(0, request.Price);
        entity.IsFreeWithVip = request.IsFreeWithVip;
        entity.IsFeatured = request.IsFeatured;
        entity.IsActive = request.IsActive;
        entity.DisplayOrder = request.DisplayOrder;
        if (request.DefaultConfigJson != null)
            entity.DefaultConfigJson = NormalizeJson(request.DefaultConfigJson);
        entity.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        if (entity.IsActive)
        {
            await _notificationService.PublishAsync(new PublishNotificationRequest
            {
                EventType = "WEDDING_TEMPLATE",
                ActionType = "UPDATED",
                Title = $"Cập nhật mẫu thiệp: {entity.Name}",
                Message = $"Mẫu thiệp phong cách {entity.Category} vừa được làm mới chi tiết hiển thị.",
                ThumbnailUrl = entity.PreviewImageUrl,
                LinkUrl = "/mau-thiep-cuoi",
                EntityId = entity.TemplateId,
                CreatedBy = TryGetCurrentUserId()
            });
        }

        return Ok(new { success = true, message = "Đã cập nhật mẫu thiệp cưới." });
    }

    [HttpDelete("{templateId:long}")]
    public async Task<IActionResult> DeleteTemplate(long templateId)
    {
        var entity = await _context.WeddingTemplates
            .Include(t => t.CoupleWeddings)
            .FirstOrDefaultAsync(t => t.TemplateId == templateId);

        if (entity == null)
            return NotFound(new { success = false, message = "Không tìm thấy mẫu thiệp cưới." });

        if (entity.CoupleWeddings.Count > 0)
        {
            return BadRequest(new
            {
                success = false,
                message = $"Mẫu này đang được {entity.CoupleWeddings.Count} trang cưới sử dụng nên không thể xóa. Bạn hãy tắt trạng thái Hiển thị thay vì xóa."
            });
        }

        _context.WeddingTemplates.Remove(entity);
        await _context.SaveChangesAsync();
        return Ok(new { success = true, message = "Đã xóa mẫu thiệp cưới." });
    }

    [HttpGet("couple-weddings")]
    public async Task<ActionResult<PagedAdminResponse<AdminCoupleWeddingRowDto>>> GetCoupleWeddings(
        [FromQuery] string? search = null,
        [FromQuery] string? status = "ALL",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize <= 0 || pageSize > 50) pageSize = 10;

        var query = _context.CoupleWeddings
            .AsNoTracking()
            .Include(w => w.Template)
            .Include(w => w.User)
            .Include(w => w.Booking)
            .Include(w => w.WeddingRsvps)
            .Include(w => w.WeddingWishes)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(w =>
                w.Slug.ToLower().Contains(term) ||
                w.GroomName.ToLower().Contains(term) ||
                w.BrideName.ToLower().Contains(term) ||
                w.Title.ToLower().Contains(term) ||
                w.User.Email.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(status) && !status.Equals("ALL", StringComparison.OrdinalIgnoreCase))
        {
            var st = status.Trim().ToUpper();
            query = query.Where(w => w.Status == st);
        }

        var totalItems = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

        var rows = await query
            .OrderByDescending(w => w.UpdatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(w => new AdminCoupleWeddingRowDto
            {
                WeddingId = w.WeddingId,
                Slug = w.Slug,
                Title = w.Title,
                GroomName = w.GroomName,
                BrideName = w.BrideName,
                EventDate = w.EventDate,
                TemplateName = w.Template.Name,
                TemplateKey = w.Template.TemplateKey,
                OwnerName = w.User.FullName ?? w.User.Username,
                OwnerEmail = w.User.Email,
                BookingCode = w.Booking != null ? w.Booking.BookingCode : null,
                Status = w.Status,
                ViewCount = w.ViewCount,
                RsvpCount = w.WeddingRsvps.Count,
                WishCount = w.WeddingWishes.Count,
                PublishedAt = w.PublishedAt,
                UpdatedAt = w.UpdatedAt
            })
            .ToListAsync();

        return Ok(new PagedAdminResponse<AdminCoupleWeddingRowDto>
        {
            Success = true,
            Message = "Thành công.",
            Items = rows,
            TotalItems = totalItems,
            Page = page,
            PageSize = pageSize,
            TotalPages = totalPages
        });
    }

    [HttpPatch("couple-weddings/{weddingId:long}/status")]
    public async Task<IActionResult> UpdateCoupleWeddingStatus(
        long weddingId,
        [FromBody] UpdateCoupleWeddingStatusRequest request)
    {
        var nextStatus = request.Status?.Trim().ToUpperInvariant() ?? string.Empty;
        if (nextStatus is not ("DRAFT" or "PUBLISHED" or "ARCHIVED"))
            return BadRequest(new { success = false, message = "Trạng thái chỉ nhận DRAFT, PUBLISHED hoặc ARCHIVED." });

        var entity = await _context.CoupleWeddings.FirstOrDefaultAsync(w => w.WeddingId == weddingId);
        if (entity == null)
            return NotFound(new { success = false, message = "Không tìm thấy trang thiệp cưới." });

        entity.Status = nextStatus;
        if (nextStatus == "PUBLISHED" && !entity.PublishedAt.HasValue)
            entity.PublishedAt = DateTime.UtcNow;
        entity.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return Ok(new { success = true, message = "Đã cập nhật trạng thái trang cưới." });
    }

    [HttpDelete("couple-weddings/{weddingId:long}")]
    public async Task<IActionResult> DeleteCoupleWedding(long weddingId)
    {
        var entity = await _context.CoupleWeddings.FirstOrDefaultAsync(w => w.WeddingId == weddingId);
        if (entity == null)
            return NotFound(new { success = false, message = "Không tìm thấy trang thiệp cưới." });

        _context.CoupleWeddings.Remove(entity);
        await _context.SaveChangesAsync();
        return Ok(new { success = true, message = "Đã xóa trang thiệp cưới." });
    }

    private Guid? TryGetCurrentUserId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(raw, out var id) ? id : null;
    }

    private static string NormalizeJson(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return "{}";
        try
        {
            using var doc = JsonDocument.Parse(raw);
            return doc.RootElement.GetRawText();
        }
        catch
        {
            return "{}";
        }
    }
}
