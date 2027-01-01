using StudioWeddingServer.DTOs.NotificationDTOs;

namespace StudioWeddingServer.Services.NotificationServices;

public interface INotificationService
{
    Task<NotificationItemDto?> PublishAsync(PublishNotificationRequest request, CancellationToken ct = default);
    Task<NotificationFeedResponse> GetUserFeedAsync(Guid? userId, int limit = 25, CancellationToken ct = default);
    Task MarkAsReadAsync(Guid userId, long notificationId, CancellationToken ct = default);
    Task<int> MarkAllAsReadAsync(Guid userId, CancellationToken ct = default);
    Task DeleteForUserAsync(Guid userId, long notificationId, CancellationToken ct = default);
    Task<int> DeleteAllForUserAsync(Guid userId, CancellationToken ct = default);
}
