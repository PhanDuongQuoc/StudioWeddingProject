namespace StudioWeddingServer.DTOs.NotificationDTOs;

public class NotificationItemDto
{
    public long NotificationId { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string ActionType { get; set; } = "CREATED";
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? ThumbnailUrl { get; set; }
    public string LinkUrl { get; set; } = "/";
    public long? EntityId { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class NotificationFeedResponse
{
    public bool Success { get; set; } = true;
    public List<NotificationItemDto> Items { get; set; } = new();
    public int UnreadCount { get; set; }
}

public class PublishNotificationRequest
{
    public Guid? TargetUserId { get; set; }
    public string EventType { get; set; } = "SYSTEM";
    public string ActionType { get; set; } = "CREATED";
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? ThumbnailUrl { get; set; }
    public string LinkUrl { get; set; } = "/trang-chu";
    public long? EntityId { get; set; }
    public Guid? CreatedBy { get; set; }
}
