using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudioWeddingServer.DTOs.UserPageDTOs.ReviewDTOs;
using StudioWeddingServer.Services.UserPageServices.ReviewServices;

namespace StudioWeddingServer.Controllers.UserPageControllers;

[ApiController]
[Route("api/[controller]")]
public class ReviewController : ControllerBase
{
    private readonly IReviewService _reviewService;

    public ReviewController(IReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    private Guid? GetCurrentUserId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(raw, out var userId) ? userId : null;
    }

    [HttpGet]
    public async Task<ActionResult<ReviewListResponseDto>> GetPublicReviews(
        [FromQuery] long? packageId = null,
        [FromQuery] long? serviceId = null,
        [FromQuery] short? rating = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 6)
    {
        var result = await _reviewService.GetPublicReviewsAsync(packageId, serviceId, rating, page, pageSize);
        return Ok(result);
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<ReviewActionResponse>> CreateReview([FromBody] CreateReviewRequest request)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized(new ReviewActionResponse { Success = false, Message = "Phiên đăng nhập không hợp lệ." });
        }

        var result = await _reviewService.CreateReviewAsync(userId.Value, request);
        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }
}
