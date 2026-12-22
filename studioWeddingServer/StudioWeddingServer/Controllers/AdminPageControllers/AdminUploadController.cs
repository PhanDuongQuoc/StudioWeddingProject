using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudioWeddingServer.DTOs.AdminPageDTOs;

namespace StudioWeddingServer.Controllers.AdminPageControllers;

[ApiController]
[Route("api/admin/upload")]
[Authorize(Roles = "ADMIN,STAFF,Admin,Staff")]
public class AdminUploadController : ControllerBase
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp", ".gif"
    };

    private static readonly HashSet<string> AllowedFolders = new(StringComparer.OrdinalIgnoreCase)
    {
        "albums", "photos", "banners", "services", "packages", "general"
    };

    private const long MaxFileSizeBytes = 10 * 1024 * 1024; // 10 MB per image

    private readonly IWebHostEnvironment _env;

    public AdminUploadController(IWebHostEnvironment env)
    {
        _env = env;
    }

    [HttpPost("image")]
    [RequestSizeLimit(MaxFileSizeBytes)]
    public async Task<ActionResult<UploadImageResponse>> UploadSingleImage(
        IFormFile file,
        [FromQuery] string folder = "general")
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new UploadImageResponse { Success = false, Message = "Vui lòng chọn tệp hình ảnh." });
        }

        if (file.Length > MaxFileSizeBytes)
        {
            return BadRequest(new UploadImageResponse { Success = false, Message = "Ảnh vượt quá dung lượng tối đa 10MB." });
        }

        var ext = Path.GetExtension(file.FileName);
        if (string.IsNullOrWhiteSpace(ext) || !AllowedExtensions.Contains(ext))
        {
            return BadRequest(new UploadImageResponse { Success = false, Message = "Chỉ hỗ trợ định dạng JPG, PNG, WEBP, GIF." });
        }

        var safeFolder = AllowedFolders.Contains(folder) ? folder.ToLowerInvariant() : "general";
        var (url, fileName) = await SaveFileAsync(file, safeFolder, ext.ToLowerInvariant());

        return Ok(new UploadImageResponse
        {
            Success = true,
            Message = "Tải ảnh lên thành công.",
            Url = url,
            FileName = fileName
        });
    }

    [HttpPost("images")]
    [RequestSizeLimit(100 * 1024 * 1024)] // Up to 100 MB batch
    public async Task<ActionResult<UploadMultipleImagesResponse>> UploadMultipleImages(
        [FromForm] List<IFormFile> files,
        [FromQuery] string folder = "photos")
    {
        if (files == null || files.Count == 0)
        {
            return BadRequest(new UploadMultipleImagesResponse { Success = false, Message = "Vui lòng chọn ít nhất một tệp ảnh." });
        }

        var safeFolder = AllowedFolders.Contains(folder) ? folder.ToLowerInvariant() : "photos";
        var urls = new List<string>();

        foreach (var file in files)
        {
            if (file.Length == 0 || file.Length > MaxFileSizeBytes) continue;
            var ext = Path.GetExtension(file.FileName);
            if (string.IsNullOrWhiteSpace(ext) || !AllowedExtensions.Contains(ext)) continue;

            var (url, _) = await SaveFileAsync(file, safeFolder, ext.ToLowerInvariant());
            urls.Add(url);
        }

        if (urls.Count == 0)
        {
            return BadRequest(new UploadMultipleImagesResponse
            {
                Success = false,
                Message = "Không có ảnh hợp lệ nào được tải lên (chỉ nhận JPG/PNG/WEBP/GIF ≤ 10MB)."
            });
        }

        return Ok(new UploadMultipleImagesResponse
        {
            Success = true,
            Message = $"Đã tải lên thành công {urls.Count} hình ảnh.",
            Urls = urls
        });
    }

    private async Task<(string url, string fileName)> SaveFileAsync(IFormFile file, string folder, string ext)
    {
        var webRoot = string.IsNullOrWhiteSpace(_env.WebRootPath)
            ? Path.Combine(_env.ContentRootPath, "wwwroot")
            : _env.WebRootPath;

        var uploadDir = Path.Combine(webRoot, "uploads", folder);
        Directory.CreateDirectory(uploadDir);

        var fileName = $"{DateTime.UtcNow:yyyyMMddHHmmss}_{Guid.NewGuid():N}{ext}";
        var fullPath = Path.Combine(uploadDir, fileName);

        await using var stream = new FileStream(fullPath, FileMode.Create);
        await file.CopyToAsync(stream);

        var baseUrl = $"{Request.Scheme}://{Request.Host}";
        var publicUrl = $"{baseUrl}/uploads/{folder}/{fileName}";
        return (publicUrl, fileName);
    }
}
