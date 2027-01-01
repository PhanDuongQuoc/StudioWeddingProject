using System;
using System.Collections.Generic;

namespace StudioWeddingServer.Models;

public partial class Notification
{
    public long NotificationId { get; set; }

    public Guid? TargetUserId { get; set; }

    public string EventType { get; set; } = null!;

    public string ActionType { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string Message { get; set; } = null!;

    public string? ThumbnailUrl { get; set; }

    public string LinkUrl { get; set; } = null!;

    public long? EntityId { get; set; }

    public Guid? CreatedBy { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual User? CreatedByNavigation { get; set; }

    public virtual User? TargetUser { get; set; }

    public virtual ICollection<UserNotificationRead> UserNotificationReads { get; set; } = new List<UserNotificationRead>();
}
