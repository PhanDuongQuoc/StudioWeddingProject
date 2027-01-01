using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using StudioWeddingServer.DTOs.NotificationDTOs;
using StudioWeddingServer.Hubs;
using StudioWeddingServer.Models;

namespace StudioWeddingServer.Services.NotificationServices;

public class NotificationService : INotificationService
{
    private static readonly HashSet<string> ValidEventTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "VIDEO", "ALBUM", "SERVICE", "PACKAGE", "WEDDING_TEMPLATE", "BOOKING", "SYSTEM"
    };

    private static readonly HashSet<string> ValidActionTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "CREATED", "UPDATED", "PROMOTION", "STATUS_CHANGED"
    };

    private readonly StudioWeddingDbContext _context;
    private readonly IHubContext<NotificationHub> _hubContext;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(
        StudioWeddingDbContext context,
        IHubContext<NotificationHub> hubContext,
        ILogger<NotificationService> logger)
    {
        _context = context;
        _hubContext = hubContext;
        _logger = logger;
    }

    public async Task<NotificationItemDto?> PublishAsync(
        PublishNotificationRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Message))
            return null;

        var eventType = ValidEventTypes.Contains(request.EventType)
            ? request.EventType.Trim().ToUpperInvariant()
            : "SYSTEM";

        var actionType = ValidActionTypes.Contains(request.ActionType)
            ? request.ActionType.Trim().ToUpperInvariant()
            : "CREATED";

        var entity = new Notification
        {
            TargetUserId = request.TargetUserId,
            EventType = eventType,
            ActionType = actionType,
            Title = Truncate(request.Title.Trim(), 220),
            Message = request.Message.Trim(),
            ThumbnailUrl = string.IsNullOrWhiteSpace(request.ThumbnailUrl) ? null : request.ThumbnailUrl.Trim(),
            LinkUrl = string.IsNullOrWhiteSpace(request.LinkUrl) ? "/trang-chu" : Truncate(request.LinkUrl.Trim(), 255),
            EntityId = request.EntityId,
            CreatedBy = request.CreatedBy,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        try
        {
            _context.Notifications.Add(entity);
            await _context.SaveChangesAsync(ct);

            var dto = new NotificationItemDto
            {
                NotificationId = entity.NotificationId,
                EventType = entity.EventType,
                ActionType = entity.ActionType,
                Title = entity.Title,
                Message = entity.Message,
                ThumbnailUrl = entity.ThumbnailUrl,
                LinkUrl = entity.LinkUrl,
                EntityId = entity.EntityId,
                IsRead = false,
                CreatedAt = entity.CreatedAt
            };

            var targetGroup = entity.TargetUserId.HasValue
                ? NotificationHub.GetUserGroup(entity.TargetUserId.Value)
                : NotificationHub.BroadcastGroup;

            await _hubContext.Clients
                .Group(targetGroup)
                .SendAsync(NotificationHub.ReceiveMethod, dto, ct);

            return dto;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Không thể gửi thông báo real-time cho sự kiện {EventType}", eventType);
            return null;
        }
    }

    public async Task<NotificationFeedResponse> GetUserFeedAsync(
        Guid? userId,
        int limit = 25,
        CancellationToken ct = default)
    {
        var safeLimit = Math.Clamp(limit, 1, 50);

        var baseQuery = _context.Notifications
            .AsNoTracking()
            .Where(n => n.IsActive
                && (n.TargetUserId == null || (userId.HasValue && n.TargetUserId == userId.Value))
                && (!userId.HasValue || !_context.UserNotificationReads.Any(r =>
                    r.UserId == userId.Value && r.NotificationId == n.NotificationId && r.IsDeleted)));

        var recent = await baseQuery
            .OrderByDescending(n => n.CreatedAt)
            .ThenByDescending(n => n.NotificationId)
            .Take(safeLimit)
            .Select(n => new NotificationItemDto
            {
                NotificationId = n.NotificationId,
                EventType = n.EventType,
                ActionType = n.ActionType,
                Title = n.Title,
                Message = n.Message,
                ThumbnailUrl = n.ThumbnailUrl,
                LinkUrl = n.LinkUrl,
                EntityId = n.EntityId,
                IsRead = false,
                CreatedAt = n.CreatedAt
            })
            .ToListAsync(ct);

        int unreadCount = recent.Count;

        if (userId.HasValue && recent.Count > 0)
        {
            var ids = recent.Select(x => x.NotificationId).ToList();
            var readList = await _context.UserNotificationReads
                .AsNoTracking()
                .Where(r => r.UserId == userId.Value && !r.IsDeleted && ids.Contains(r.NotificationId))
                .Select(r => r.NotificationId)
                .ToListAsync(ct);

            var readSet = new HashSet<long>(readList);

            foreach (var item in recent)
            {
                item.IsRead = readSet.Contains(item.NotificationId);
            }

            unreadCount = await baseQuery
                .CountAsync(n => !_context.UserNotificationReads.Any(r =>
                    r.UserId == userId.Value && r.NotificationId == n.NotificationId), ct);
        }

        return new NotificationFeedResponse
        {
            Success = true,
            Items = recent,
            UnreadCount = unreadCount
        };
    }

    public async Task MarkAsReadAsync(Guid userId, long notificationId, CancellationToken ct = default)
    {
        var notifExists = await _context.Notifications
            .AsNoTracking()
            .AnyAsync(n => n.NotificationId == notificationId && n.IsActive, ct);

        if (!notifExists) return;

        var alreadyRead = await _context.UserNotificationReads
            .AsNoTracking()
            .AnyAsync(r => r.UserId == userId && r.NotificationId == notificationId, ct);

        if (alreadyRead) return;

        _context.UserNotificationReads.Add(new UserNotificationRead
        {
            UserId = userId,
            NotificationId = notificationId,
            ReadAt = DateTime.UtcNow,
            IsDeleted = false
        });

        try
        {
            await _context.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            // Bỏ qua nếu request đồng thời đã ghi trước đó
        }
    }

    public async Task<int> MarkAllAsReadAsync(Guid userId, CancellationToken ct = default)
    {
        var unreadIds = await _context.Notifications
            .AsNoTracking()
            .Where(n => n.IsActive
                && (n.TargetUserId == null || n.TargetUserId == userId)
                && !_context.UserNotificationReads.Any(r => r.UserId == userId && r.NotificationId == n.NotificationId))
            .Select(n => n.NotificationId)
            .ToListAsync(ct);

        if (unreadIds.Count == 0) return 0;

        var now = DateTime.UtcNow;
        var rows = unreadIds.Select(id => new UserNotificationRead
        {
            UserId = userId,
            NotificationId = id,
            ReadAt = now,
            IsDeleted = false
        }).ToList();

        _context.UserNotificationReads.AddRange(rows);
        try
        {
            await _context.SaveChangesAsync(ct);
            return rows.Count;
        }
        catch (DbUpdateException)
        {
            return 0;
        }
    }

    public async Task DeleteForUserAsync(Guid userId, long notificationId, CancellationToken ct = default)
    {
        var notifExists = await _context.Notifications
            .AsNoTracking()
            .AnyAsync(n => n.NotificationId == notificationId && n.IsActive, ct);

        if (!notifExists) return;

        var now = DateTime.UtcNow;
        var existing = await _context.UserNotificationReads
            .FirstOrDefaultAsync(r => r.UserId == userId && r.NotificationId == notificationId, ct);

        if (existing != null)
        {
            if (existing.IsDeleted) return;
            existing.IsDeleted = true;
            existing.DeletedAt = now;
        }
        else
        {
            _context.UserNotificationReads.Add(new UserNotificationRead
            {
                UserId = userId,
                NotificationId = notificationId,
                ReadAt = now,
                IsDeleted = true,
                DeletedAt = now
            });
        }

        try
        {
            await _context.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            // Bỏ qua nếu request đồng thời đã cập nhật trước đó
        }
    }

    public async Task<int> DeleteAllForUserAsync(Guid userId, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;

        var existingActiveReads = await _context.UserNotificationReads
            .Where(r => r.UserId == userId && !r.IsDeleted)
            .ToListAsync(ct);

        foreach (var row in existingActiveReads)
        {
            row.IsDeleted = true;
            row.DeletedAt = now;
        }

        var unseenIds = await _context.Notifications
            .AsNoTracking()
            .Where(n => n.IsActive
                && (n.TargetUserId == null || n.TargetUserId == userId)
                && !_context.UserNotificationReads.Any(r => r.UserId == userId && r.NotificationId == n.NotificationId))
            .Select(n => n.NotificationId)
            .ToListAsync(ct);

        if (unseenIds.Count > 0)
        {
            var newRows = unseenIds.Select(id => new UserNotificationRead
            {
                UserId = userId,
                NotificationId = id,
                ReadAt = now,
                IsDeleted = true,
                DeletedAt = now
            }).ToList();

            _context.UserNotificationReads.AddRange(newRows);
        }

        var totalAffected = existingActiveReads.Count + unseenIds.Count;
        if (totalAffected == 0) return 0;

        try
        {
            await _context.SaveChangesAsync(ct);
            return totalAffected;
        }
        catch (DbUpdateException)
        {
            return 0;
        }
    }

    private static string Truncate(string text, int maxLength)
    {
        return text.Length <= maxLength ? text : text[..maxLength];
    }
}
