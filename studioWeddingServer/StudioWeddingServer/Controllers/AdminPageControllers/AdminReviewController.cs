using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudioWeddingServer.DTOs.AdminPageDTOs;
using StudioWeddingServer.Services.AdminPageServices.AdminReviewServices;

namespace StudioWeddingServer.Controllers.AdminPageControllers;

[ApiController]
[Route("api/admin/review")]
[Authorize(Roles = "ADMIN,STAFF,Admin,Staff")]
public class AdminReviewController : ControllerBase
{
    private readonly IAdminReviewService _reviewService;

    public AdminReviewController(IAdminReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedAdminResponse<AdminReviewRowDto>>> GetReviews(
        [FromQuery] string? approval = "ALL",
        [FromQuery] short? rating = null,
        [FromQuery] string? search = null,
        [FromQuery] string? sortBy = "createdAt",
        [FromQuery] string? sortDir = "desc",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12)
    {
        var result = await _reviewService.GetReviewsAsync(approval, rating, search, sortBy, sortDir, page, pageSize);
        return Ok(result);
    }

    [HttpPut("{reviewId:long}/approval")]
    public async Task<IActionResult> SetApproval(long reviewId, [FromBody] UpdateReviewApprovalRequest request)
    {
        var message = await _reviewService.SetApprovalAsync(reviewId, request);
        return Ok(new { success = true, message });
    }

    [HttpDelete("{reviewId:long}")]
    public async Task<IActionResult> DeleteReview(long reviewId)
    {
        await _reviewService.DeleteReviewAsync(reviewId);
        return Ok(new { success = true, message = "Đã xóa đánh giá." });
    }
}
