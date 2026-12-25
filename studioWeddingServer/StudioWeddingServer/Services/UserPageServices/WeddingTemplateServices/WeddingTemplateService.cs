using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using StudioWeddingServer.DTOs.UserPageDTOs.WeddingTemplateDTOs;
using StudioWeddingServer.Models;

namespace StudioWeddingServer.Services.UserPageServices.WeddingTemplateServices;

public class WeddingTemplateService : IWeddingTemplateService
{
    private static readonly HashSet<string> ValidStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "DRAFT", "PUBLISHED", "ARCHIVED"
    };

    private static readonly HashSet<string> ValidSides = new(StringComparer.OrdinalIgnoreCase)
    {
        "GROOM", "BRIDE", "BOTH"
    };

    private static readonly HashSet<string> ValidAttendance = new(StringComparer.OrdinalIgnoreCase)
    {
        "ATTENDING", "DECLINED", "MAYBE"
    };

    private readonly StudioWeddingDbContext _context;

    public WeddingTemplateService(StudioWeddingDbContext context)
    {
        _context = context;
    }

    public async Task<List<WeddingTemplateItemDto>> GetActiveTemplatesAsync()
    {
        return await _context.WeddingTemplates
            .AsNoTracking()
            .Where(t => t.IsActive)
            .OrderBy(t => t.DisplayOrder)
            .ThenBy(t => t.TemplateId)
            .Select(t => new WeddingTemplateItemDto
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
                DisplayOrder = t.DisplayOrder,
                DefaultConfigJson = t.DefaultConfigJson
            })
            .ToListAsync();
    }

    public async Task<List<UserStudioPhotoOptionDto>> GetStudioGalleryPhotosAsync(int limit = 48)
    {
        var safeLimit = Math.Clamp(limit, 1, 80);
        return await _context.Photos
            .AsNoTracking()
            .Include(p => p.Album)
            .Where(p => p.Album != null && p.Album.IsActive)
            .OrderByDescending(p => p.Album.IsFeatured)
            .ThenBy(p => p.Album.DisplayOrder)
            .ThenBy(p => p.DisplayOrder)
            .Take(safeLimit)
            .Select(p => new UserStudioPhotoOptionDto
            {
                PhotoId = p.PhotoId,
                AlbumId = p.AlbumId,
                AlbumTitle = p.Album.Title,
                ImageUrl = p.ImageUrl,
                Caption = p.Caption
            })
            .ToListAsync();
    }

    public async Task<List<CoupleWeddingSummaryDto>> GetMyWeddingsAsync(Guid userId)
    {
        return await _context.CoupleWeddings
            .AsNoTracking()
            .Include(w => w.Template)
            .Include(w => w.Booking)
            .Include(w => w.WeddingRsvps)
            .Include(w => w.WeddingWishes)
            .Where(w => w.UserId == userId)
            .OrderByDescending(w => w.UpdatedAt)
            .Select(w => new CoupleWeddingSummaryDto
            {
                WeddingId = w.WeddingId,
                TemplateId = w.TemplateId,
                TemplateName = w.Template.Name,
                TemplateKey = w.Template.TemplateKey,
                BookingId = w.BookingId,
                BookingCode = w.Booking != null ? w.Booking.BookingCode : null,
                Slug = w.Slug,
                Title = w.Title,
                GroomName = w.GroomName,
                BrideName = w.BrideName,
                EventDate = w.EventDate,
                VenueName = w.VenueName,
                CoverImageUrl = w.CoverImageUrl,
                Status = w.Status,
                ViewCount = w.ViewCount,
                RsvpCount = w.WeddingRsvps.Count,
                TotalAttendingGuests = w.WeddingRsvps
                    .Where(r => r.AttendanceStatus == "ATTENDING")
                    .Sum(r => r.GuestCount),
                WishCount = w.WeddingWishes.Count,
                PublishedAt = w.PublishedAt,
                UpdatedAt = w.UpdatedAt
            })
            .ToListAsync();
    }

    public async Task<CoupleWeddingDetailDto?> GetMyWeddingByIdAsync(Guid userId, long weddingId)
    {
        var w = await _context.CoupleWeddings
            .AsNoTracking()
            .Include(x => x.Template)
            .Include(x => x.Booking)
            .Include(x => x.WeddingRsvps)
            .Include(x => x.WeddingWishes)
            .FirstOrDefaultAsync(x => x.WeddingId == weddingId && x.UserId == userId);

        if (w == null) return null;
        return MapDetail(w);
    }

    public async Task<(bool Success, string Message, CoupleWeddingDetailDto? Data)> CreateMyWeddingAsync(
        Guid userId,
        CreateCoupleWeddingRequest request)
    {
        var groom = request.GroomName?.Trim() ?? string.Empty;
        var bride = request.BrideName?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(groom) || string.IsNullOrWhiteSpace(bride))
        {
            return (false, "Vui lòng nhập đầy đủ tên Chú rể và tên Cô dâu.", null);
        }

        var template = await _context.WeddingTemplates
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.TemplateId == request.TemplateId && t.IsActive);

        if (template == null)
        {
            return (false, "Mẫu thiệp cưới đã chọn không tồn tại hoặc đang tạm ẩn.", null);
        }

        long? verifiedBookingId = null;
        if (request.BookingId.HasValue)
        {
            var ownsBooking = await _context.Bookings
                .AsNoTracking()
                .AnyAsync(b => b.BookingId == request.BookingId.Value && b.Customer.UserId == userId);
            if (ownsBooking) verifiedBookingId = request.BookingId.Value;
        }

        var title = string.IsNullOrWhiteSpace(request.Title)
            ? $"Lễ Thành Hôn {groom} & {bride}"
            : request.Title.Trim();

        var baseSlug = NormalizeSlug(
            string.IsNullOrWhiteSpace(request.Slug) ? $"{groom}-{bride}" : request.Slug
        );
        if (string.IsNullOrWhiteSpace(baseSlug)) baseSlug = $"hy-su-{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}";

        var uniqueSlug = await EnsureUniqueSlugAsync(baseSlug, null);

        var status = NormalizeStatus(request.Status, "DRAFT");
        var normalizedJson = NormalizeJson(request.ContentJson);
        var now = DateTime.UtcNow;

        var entity = new CoupleWedding
        {
            UserId = userId,
            BookingId = verifiedBookingId,
            TemplateId = template.TemplateId,
            Slug = uniqueSlug,
            Title = title,
            GroomName = groom,
            BrideName = bride,
            EventDate = request.EventDate,
            VenueName = request.VenueName?.Trim(),
            VenueAddress = request.VenueAddress?.Trim(),
            CoverImageUrl = request.CoverImageUrl?.Trim(),
            MusicUrl = request.MusicUrl?.Trim(),
            ContentJson = normalizedJson,
            Status = status,
            ViewCount = 0,
            PublishedAt = status == "PUBLISHED" ? now : null,
            CreatedAt = now,
            UpdatedAt = now
        };

        _context.CoupleWeddings.Add(entity);
        await _context.SaveChangesAsync();

        var created = await GetMyWeddingByIdAsync(userId, entity.WeddingId);
        return (true, "Đã khởi tạo trang thiệp cưới thành công.", created);
    }

    public async Task<(bool Success, string Message, CoupleWeddingDetailDto? Data)> UpdateMyWeddingAsync(
        Guid userId,
        long weddingId,
        UpdateCoupleWeddingRequest request)
    {
        var entity = await _context.CoupleWeddings
            .FirstOrDefaultAsync(w => w.WeddingId == weddingId && w.UserId == userId);

        if (entity == null)
        {
            return (false, "Không tìm thấy trang thiệp cưới của bạn.", null);
        }

        var groom = request.GroomName?.Trim() ?? string.Empty;
        var bride = request.BrideName?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(groom) || string.IsNullOrWhiteSpace(bride))
        {
            return (false, "Vui lòng nhập đầy đủ tên Chú rể và tên Cô dâu.", null);
        }

        var templateExists = await _context.WeddingTemplates
            .AsNoTracking()
            .AnyAsync(t => t.TemplateId == request.TemplateId && t.IsActive);

        if (!templateExists)
        {
            return (false, "Mẫu thiệp cưới đã chọn không khả dụng.", null);
        }

        if (!string.IsNullOrWhiteSpace(request.Slug))
        {
            var desiredSlug = NormalizeSlug(request.Slug);
            if (!string.IsNullOrWhiteSpace(desiredSlug) &&
                !string.Equals(desiredSlug, entity.Slug, StringComparison.OrdinalIgnoreCase))
            {
                var slugTaken = await _context.CoupleWeddings
                    .AsNoTracking()
                    .AnyAsync(w => w.Slug == desiredSlug && w.WeddingId != weddingId);

                if (slugTaken)
                {
                    return (false, $"Đường dẫn '/thiep-cuoi/{desiredSlug}' đã có cặp đôi khác sử dụng. Vui lòng chọn đường dẫn khác.", null);
                }

                entity.Slug = desiredSlug;
            }
        }

        var nextStatus = NormalizeStatus(request.Status, entity.Status);
        var now = DateTime.UtcNow;

        entity.TemplateId = request.TemplateId;
        entity.Title = string.IsNullOrWhiteSpace(request.Title)
            ? $"Lễ Thành Hôn {groom} & {bride}"
            : request.Title.Trim();
        entity.GroomName = groom;
        entity.BrideName = bride;
        entity.EventDate = request.EventDate;
        entity.VenueName = request.VenueName?.Trim();
        entity.VenueAddress = request.VenueAddress?.Trim();
        entity.CoverImageUrl = request.CoverImageUrl?.Trim();
        entity.MusicUrl = request.MusicUrl?.Trim();
        if (request.ContentJson != null)
        {
            entity.ContentJson = NormalizeJson(request.ContentJson);
        }

        entity.Status = nextStatus;
        if (nextStatus == "PUBLISHED" && !entity.PublishedAt.HasValue)
        {
            entity.PublishedAt = now;
        }
        entity.UpdatedAt = now;

        await _context.SaveChangesAsync();

        var updated = await GetMyWeddingByIdAsync(userId, weddingId);
        return (true, "Đã lưu thay đổi trang thiệp cưới.", updated);
    }

    public async Task<(bool Success, string Message)> DeleteMyWeddingAsync(Guid userId, long weddingId)
    {
        var entity = await _context.CoupleWeddings
            .FirstOrDefaultAsync(w => w.WeddingId == weddingId && w.UserId == userId);

        if (entity == null) return (false, "Không tìm thấy trang thiệp cưới.");

        _context.CoupleWeddings.Remove(entity);
        await _context.SaveChangesAsync();
        return (true, "Đã xóa trang thiệp cưới.");
    }

    public async Task<CoupleWeddingGuestsDashboardDto?> GetMyWeddingGuestsAsync(Guid userId, long weddingId)
    {
        var wedding = await _context.CoupleWeddings
            .AsNoTracking()
            .Include(w => w.WeddingRsvps)
            .Include(w => w.WeddingWishes)
            .FirstOrDefaultAsync(w => w.WeddingId == weddingId && w.UserId == userId);

        if (wedding == null) return null;

        var rsvps = wedding.WeddingRsvps
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new WeddingRsvpItemDto
            {
                RsvpId = r.RsvpId,
                GuestName = r.GuestName,
                Phone = r.Phone,
                GuestSide = r.GuestSide,
                AttendanceStatus = r.AttendanceStatus,
                GuestCount = r.GuestCount,
                Note = r.Note,
                CreatedAt = r.CreatedAt
            })
            .ToList();

        var wishes = wedding.WeddingWishes
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new WeddingWishItemDto
            {
                WishId = x.WishId,
                GuestName = x.GuestName,
                Relationship = x.Relationship,
                Message = x.Message,
                IsVisible = x.IsVisible,
                CreatedAt = x.CreatedAt
            })
            .ToList();

        var attendingList = rsvps.Where(r => r.AttendanceStatus == "ATTENDING").ToList();

        return new CoupleWeddingGuestsDashboardDto
        {
            WeddingId = wedding.WeddingId,
            Slug = wedding.Slug,
            TotalRsvpSubmissions = rsvps.Count,
            AttendingCount = attendingList.Count,
            DeclinedCount = rsvps.Count(r => r.AttendanceStatus == "DECLINED"),
            MaybeCount = rsvps.Count(r => r.AttendanceStatus == "MAYBE"),
            TotalExpectedGuests = attendingList.Sum(r => r.GuestCount),
            GroomSideGuests = attendingList.Where(r => r.GuestSide == "GROOM").Sum(r => r.GuestCount),
            BrideSideGuests = attendingList.Where(r => r.GuestSide == "BRIDE").Sum(r => r.GuestCount),
            BothSideGuests = attendingList.Where(r => r.GuestSide == "BOTH").Sum(r => r.GuestCount),
            Rsvps = rsvps,
            Wishes = wishes
        };
    }

    public async Task<(bool Success, string Message)> ToggleWishVisibilityAsync(
        Guid userId,
        long weddingId,
        long wishId,
        bool isVisible)
    {
        var wish = await _context.WeddingWishes
            .Include(x => x.Wedding)
            .FirstOrDefaultAsync(x => x.WishId == wishId && x.WeddingId == weddingId && x.Wedding.UserId == userId);

        if (wish == null) return (false, "Không tìm thấy lời chúc.");

        wish.IsVisible = isVisible;
        await _context.SaveChangesAsync();
        return (true, isVisible ? "Đã hiển thị lại lời chúc." : "Đã ẩn lời chúc khỏi trang cưới.");
    }

    public async Task<(bool Success, string Message)> DeleteRsvpAsync(Guid userId, long weddingId, long rsvpId)
    {
        var rsvp = await _context.WeddingRsvps
            .Include(x => x.Wedding)
            .FirstOrDefaultAsync(x => x.RsvpId == rsvpId && x.WeddingId == weddingId && x.Wedding.UserId == userId);

        if (rsvp == null) return (false, "Không tìm thấy lượt xác nhận tham dự.");

        _context.WeddingRsvps.Remove(rsvp);
        await _context.SaveChangesAsync();
        return (true, "Đã xóa lượt xác nhận tham dự.");
    }

    // ==================== PUBLIC INVITATION ====================

    public async Task<PublicWeddingInvitationDto?> GetPublicInvitationAsync(string slug, Guid? viewerUserId)
    {
        var normalized = slug.Trim().ToLowerInvariant();
        var wedding = await _context.CoupleWeddings
            .Include(w => w.Template)
            .Include(w => w.WeddingWishes)
            .FirstOrDefaultAsync(w => w.Slug.ToLower() == normalized);

        if (wedding == null) return null;

        // Cho phép chủ sở hữu xem trước bản DRAFT; khách ngoài chỉ xem được khi PUBLISHED
        var isOwner = viewerUserId.HasValue && wedding.UserId == viewerUserId.Value;
        if (wedding.Status != "PUBLISHED" && !isOwner)
        {
            return null;
        }

        if (!isOwner)
        {
            wedding.ViewCount += 1;
            await _context.SaveChangesAsync();
        }

        return new PublicWeddingInvitationDto
        {
            WeddingId = wedding.WeddingId,
            Slug = wedding.Slug,
            TemplateKey = wedding.Template.TemplateKey,
            TemplateName = wedding.Template.Name,
            Title = wedding.Title,
            GroomName = wedding.GroomName,
            BrideName = wedding.BrideName,
            EventDate = wedding.EventDate,
            VenueName = wedding.VenueName,
            VenueAddress = wedding.VenueAddress,
            CoverImageUrl = wedding.CoverImageUrl,
            MusicUrl = wedding.MusicUrl,
            ContentJson = wedding.ContentJson,
            ViewCount = wedding.ViewCount,
            Wishes = wedding.WeddingWishes
                .Where(x => x.IsVisible)
                .OrderByDescending(x => x.CreatedAt)
                .Take(100)
                .Select(x => new WeddingWishItemDto
                {
                    WishId = x.WishId,
                    GuestName = x.GuestName,
                    Relationship = x.Relationship,
                    Message = x.Message,
                    IsVisible = x.IsVisible,
                    CreatedAt = x.CreatedAt
                })
                .ToList()
        };
    }

    public async Task<(bool Success, string Message, WeddingRsvpItemDto? Data)> SubmitPublicRsvpAsync(
        string slug,
        SubmitWeddingRsvpRequest request)
    {
        var guestName = request.GuestName?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(guestName))
        {
            return (false, "Vui lòng nhập họ tên của bạn.", null);
        }

        var normalized = slug.Trim().ToLowerInvariant();
        var wedding = await _context.CoupleWeddings
            .AsNoTracking()
            .FirstOrDefaultAsync(w => w.Slug.ToLower() == normalized && w.Status == "PUBLISHED");

        if (wedding == null)
        {
            return (false, "Thiệp cưới chưa xuất bản hoặc không tồn tại.", null);
        }

        var side = ValidSides.Contains(request.GuestSide?.Trim() ?? string.Empty)
            ? request.GuestSide!.Trim().ToUpperInvariant()
            : "BOTH";

        var attendance = ValidAttendance.Contains(request.AttendanceStatus?.Trim() ?? string.Empty)
            ? request.AttendanceStatus!.Trim().ToUpperInvariant()
            : "ATTENDING";

        var guestCount = attendance == "DECLINED"
            ? 0
            : Math.Clamp(request.GuestCount <= 0 ? 1 : request.GuestCount, 1, 20);

        var entity = new WeddingRsvp
        {
            WeddingId = wedding.WeddingId,
            GuestName = guestName,
            Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim(),
            GuestSide = side,
            AttendanceStatus = attendance,
            GuestCount = guestCount,
            Note = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _context.WeddingRsvps.Add(entity);
        await _context.SaveChangesAsync();

        return (true, "Đã ghi nhận xác nhận tham dự. Cảm ơn bạn rất nhiều!", new WeddingRsvpItemDto
        {
            RsvpId = entity.RsvpId,
            GuestName = entity.GuestName,
            Phone = entity.Phone,
            GuestSide = entity.GuestSide,
            AttendanceStatus = entity.AttendanceStatus,
            GuestCount = entity.GuestCount,
            Note = entity.Note,
            CreatedAt = entity.CreatedAt
        });
    }

    public async Task<(bool Success, string Message, WeddingWishItemDto? Data)> SubmitPublicWishAsync(
        string slug,
        SubmitWeddingWishRequest request)
    {
        var guestName = request.GuestName?.Trim() ?? string.Empty;
        var message = request.Message?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(guestName) || string.IsNullOrWhiteSpace(message))
        {
            return (false, "Vui lòng nhập tên và lời chúc mừng gửi tới cặp đôi.", null);
        }

        var normalized = slug.Trim().ToLowerInvariant();
        var wedding = await _context.CoupleWeddings
            .AsNoTracking()
            .FirstOrDefaultAsync(w => w.Slug.ToLower() == normalized && w.Status == "PUBLISHED");

        if (wedding == null)
        {
            return (false, "Thiệp cưới chưa xuất bản hoặc không tồn tại.", null);
        }

        var entity = new WeddingWish
        {
            WeddingId = wedding.WeddingId,
            GuestName = guestName,
            Relationship = string.IsNullOrWhiteSpace(request.Relationship) ? null : request.Relationship.Trim(),
            Message = message,
            IsVisible = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.WeddingWishes.Add(entity);
        await _context.SaveChangesAsync();

        return (true, "Cảm ơn bạn đã gửi lời chúc phúc tới cô dâu & chú rể!", new WeddingWishItemDto
        {
            WishId = entity.WishId,
            GuestName = entity.GuestName,
            Relationship = entity.Relationship,
            Message = entity.Message,
            IsVisible = entity.IsVisible,
            CreatedAt = entity.CreatedAt
        });
    }

    // ==================== HELPERS ====================

    private static CoupleWeddingDetailDto MapDetail(CoupleWedding w)
    {
        return new CoupleWeddingDetailDto
        {
            WeddingId = w.WeddingId,
            TemplateId = w.TemplateId,
            TemplateName = w.Template.Name,
            TemplateKey = w.Template.TemplateKey,
            BookingId = w.BookingId,
            BookingCode = w.Booking?.BookingCode,
            Slug = w.Slug,
            Title = w.Title,
            GroomName = w.GroomName,
            BrideName = w.BrideName,
            EventDate = w.EventDate,
            VenueName = w.VenueName,
            VenueAddress = w.VenueAddress,
            CoverImageUrl = w.CoverImageUrl,
            MusicUrl = w.MusicUrl,
            ContentJson = w.ContentJson,
            Status = w.Status,
            ViewCount = w.ViewCount,
            RsvpCount = w.WeddingRsvps.Count,
            TotalAttendingGuests = w.WeddingRsvps
                .Where(r => r.AttendanceStatus == "ATTENDING")
                .Sum(r => r.GuestCount),
            WishCount = w.WeddingWishes.Count,
            PublishedAt = w.PublishedAt,
            UpdatedAt = w.UpdatedAt
        };
    }

    private async Task<string> EnsureUniqueSlugAsync(string baseSlug, long? excludeWeddingId)
    {
        var candidate = baseSlug;
        var suffix = 2;
        while (await _context.CoupleWeddings.AsNoTracking().AnyAsync(w =>
            w.Slug == candidate && (!excludeWeddingId.HasValue || w.WeddingId != excludeWeddingId.Value)))
        {
            candidate = $"{baseSlug}-{suffix}";
            suffix++;
        }
        return candidate;
    }

    private static string NormalizeStatus(string? raw, string fallback)
    {
        var upper = raw?.Trim().ToUpperInvariant() ?? string.Empty;
        return ValidStatuses.Contains(upper) ? upper : fallback;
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

    private static string NormalizeSlug(string input)
    {
        var normalized = input.Trim().ToLowerInvariant()
            .Replace('đ', 'd')
            .Normalize(NormalizationForm.FormD);

        var sb = new StringBuilder();
        foreach (var ch in normalized)
        {
            var cat = CharUnicodeInfo.GetUnicodeCategory(ch);
            if (cat != UnicodeCategory.NonSpacingMark)
            {
                sb.Append(ch);
            }
        }

        var ascii = sb.ToString().Normalize(NormalizationForm.FormC);
        ascii = Regex.Replace(ascii, @"[^a-z0-9]+", "-").Trim('-');
        return ascii.Length > 120 ? ascii[..120].Trim('-') : ascii;
    }
}
