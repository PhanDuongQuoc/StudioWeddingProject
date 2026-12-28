using Microsoft.AspNetCore.Mvc;
using StudioWeddingServer.Services.UserPageServices.VideoServices;

namespace StudioWeddingServer.Controllers.UserPageControllers;

[ApiController]
[Route("api/[controller]")]
public class WeddingVideoController : ControllerBase
{
    private readonly IWeddingVideoService _videoService;

    public WeddingVideoController(IWeddingVideoService videoService)
    {
        _videoService = videoService;
    }

    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories()
    {
        var items = await _videoService.GetActiveCategoriesAsync();
        return Ok(new { success = true, data = items });
    }

    [HttpGet]
    public async Task<IActionResult> GetVideos(
        [FromQuery] string? categorySlug = null,
        [FromQuery] string? search = null,
        [FromQuery] bool featuredOnly = false)
    {
        var items = await _videoService.GetActiveVideosAsync(categorySlug, search, featuredOnly);
        return Ok(new { success = true, data = items });
    }

    [HttpGet("{slug}")]
    public async Task<IActionResult> GetVideoBySlug(string slug)
    {
        var detail = await _videoService.GetVideoDetailBySlugAsync(slug);
        if (detail == null)
        {
            return NotFound(new { success = false, message = "Không tìm thấy video cưới này." });
        }

        return Ok(new { success = true, data = detail });
    }
}
