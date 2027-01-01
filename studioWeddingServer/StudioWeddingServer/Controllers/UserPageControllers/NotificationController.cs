using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudioWeddingServer.DTOs.NotificationDTOs;
using StudioWeddingServer.Services.NotificationServices;

namespace StudioWeddingServer.Controllers.UserPageControllers;

[ApiController]
[Route("api/notifications")]
public class NotificationController : ControllerBase
{
    private readonly INotificationService _notificationService;

    public NotificationController(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<NotificationFeedResponse>> GetFeed(
        [FromQuery] int limit = 25,
        CancellationToken ct = default)
    {
        var userId = TryGetCurrentUserId();
        var result = await _notificationService.GetUserFeedAsync(userId, limit, ct);
        return Ok(result);
    }

    [HttpPost("{notificationId:long}/read")]
    [Authorize]
    public async Task<IActionResult> MarkAsRead(long notificationId, CancellationToken ct = default)
    {
        var userId = TryGetCurrentUserId();
        if (!userId.HasValue) return Unauthorized();

        await _notificationService.MarkAsReadAsync(userId.Value, notificationId, ct);
        return Ok(new { success = true });
    }

    [HttpPost("read-all")]
    [Authorize]
    public async Task<IActionResult> MarkAllAsRead(CancellationToken ct = default)
    {
        var userId = TryGetCurrentUserId();
        if (!userId.HasValue) return Unauthorized();

        var marked = await _notificationService.MarkAllAsReadAsync(userId.Value, ct);
        return Ok(new { success = true, markedCount = marked });
    }

    [HttpDelete("{notificationId:long}")]
    [Authorize]
    public async Task<IActionResult> DeleteNotification(long notificationId, CancellationToken ct = default)
    {
        var userId = TryGetCurrentUserId();
        if (!userId.HasValue) return Unauthorized();

        await _notificationService.DeleteForUserAsync(userId.Value, notificationId, ct);
        return Ok(new { success = true });
    }

    [HttpDelete]
    [Authorize]
    public async Task<IActionResult> DeleteAllNotifications(CancellationToken ct = default)
    {
        var userId = TryGetCurrentUserId();
        if (!userId.HasValue) return Unauthorized();

        var deleted = await _notificationService.DeleteAllForUserAsync(userId.Value, ct);
        return Ok(new { success = true, deletedCount = deleted });
    }

    private Guid? TryGetCurrentUserId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(raw, out var id) ? id : null;
    }
}
