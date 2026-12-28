using Microsoft.EntityFrameworkCore;
using StudioWeddingServer.DTOs.UserPageDTOs.VideoDTOs;
using StudioWeddingServer.Models;

namespace StudioWeddingServer.Services.UserPageServices.VideoServices;

public class WeddingVideoService : IWeddingVideoService
{
    private readonly StudioWeddingDbContext _context;

    public WeddingVideoService(StudioWeddingDbContext context)
    {
        _context = context;
    }

    public async Task<List<VideoCategoryDto>> GetActiveCategoriesAsync()
    {
        return await _context.VideoCategories
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.CategoryId)
            .Select(c => new VideoCategoryDto
            {
                CategoryId = c.CategoryId,
                Name = c.Name,
                Slug = c.Slug,
                Description = c.Description,
                VideoCount = c.WeddingVideos.Count(v => v.IsActive)
            })
            .ToListAsync();
    }

    public async Task<List<WeddingVideoCardDto>> GetActiveVideosAsync(
        string? categorySlug = null,
        string? search = null,
        bool featuredOnly = false)
    {
        var query = _context.WeddingVideos
            .AsNoTracking()
            .Include(v => v.Category)
            .Include(v => v.Album)
            .Where(v => v.IsActive && v.Category.IsActive)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(categorySlug) &&
            !categorySlug.Equals("all", StringComparison.OrdinalIgnoreCase))
        {
            var slugLower = categorySlug.Trim().ToLower();
            query = query.Where(v => v.Category.Slug.ToLower() == slugLower);
        }

        if (featuredOnly)
        {
            query = query.Where(v => v.IsFeatured);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(v =>
                v.Title.ToLower().Contains(term) ||
                (v.CoupleName != null && v.CoupleName.ToLower().Contains(term)) ||
                (v.Location != null && v.Location.ToLower().Contains(term)) ||
                (v.Description != null && v.Description.ToLower().Contains(term)));
        }

        return await query
            .OrderByDescending(v => v.IsFeatured)
            .ThenBy(v => v.DisplayOrder)
            .ThenByDescending(v => v.CreatedAt)
            .Select(v => new WeddingVideoCardDto
            {
                VideoId = v.VideoId,
                CategoryId = v.CategoryId,
                CategoryName = v.Category.Name,
                CategorySlug = v.Category.Slug,
                AlbumId = v.AlbumId,
                AlbumSlug = v.Album != null && v.Album.IsActive ? v.Album.Slug : null,
                AlbumTitle = v.Album != null && v.Album.IsActive ? v.Album.Title : null,
                Title = v.Title,
                Slug = v.Slug,
                CoupleName = v.CoupleName,
                Location = v.Location,
                ShootDate = v.ShootDate,
                Description = v.Description,
                VideoSource = v.VideoSource,
                VideoUrl = v.VideoUrl,
                EmbedId = v.EmbedId,
                ThumbnailUrl = v.ThumbnailUrl,
                DurationSeconds = v.DurationSeconds,
                ViewCount = v.ViewCount,
                IsFeatured = v.IsFeatured,
                CreatedAt = v.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<WeddingVideoDetailDto?> GetVideoDetailBySlugAsync(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug)) return null;

        var normalized = slug.Trim().ToLower();
        var video = await _context.WeddingVideos
            .Include(v => v.Category)
            .Include(v => v.Album)
                .ThenInclude(a => a!.Photos)
            .FirstOrDefaultAsync(v => v.Slug.ToLower() == normalized && v.IsActive);

        if (video == null) return null;

        video.ViewCount += 1;
        await _context.SaveChangesAsync();

        var related = await _context.WeddingVideos
            .AsNoTracking()
            .Include(v => v.Category)
            .Where(v => v.IsActive && v.VideoId != video.VideoId && v.Category.IsActive)
            .OrderByDescending(v => v.CategoryId == video.CategoryId)
            .ThenByDescending(v => v.IsFeatured)
            .ThenBy(v => v.DisplayOrder)
            .Take(4)
            .Select(v => new WeddingVideoCardDto
            {
                VideoId = v.VideoId,
                CategoryId = v.CategoryId,
                CategoryName = v.Category.Name,
                CategorySlug = v.Category.Slug,
                Title = v.Title,
                Slug = v.Slug,
                CoupleName = v.CoupleName,
                Location = v.Location,
                ShootDate = v.ShootDate,
                Description = v.Description,
                VideoSource = v.VideoSource,
                VideoUrl = v.VideoUrl,
                EmbedId = v.EmbedId,
                ThumbnailUrl = v.ThumbnailUrl,
                DurationSeconds = v.DurationSeconds,
                ViewCount = v.ViewCount,
                IsFeatured = v.IsFeatured,
                CreatedAt = v.CreatedAt
            })
            .ToListAsync();

        LinkedAlbumSummaryDto? linkedAlbum = null;
        if (video.Album != null && video.Album.IsActive)
        {
            linkedAlbum = new LinkedAlbumSummaryDto
            {
                AlbumId = video.Album.AlbumId,
                Title = video.Album.Title,
                Slug = video.Album.Slug,
                CoverImageUrl = video.Album.CoverImageUrl,
                PhotoCount = video.Album.Photos.Count
            };
        }

        return new WeddingVideoDetailDto
        {
            VideoId = video.VideoId,
            CategoryId = video.CategoryId,
            CategoryName = video.Category.Name,
            CategorySlug = video.Category.Slug,
            AlbumId = video.AlbumId,
            AlbumSlug = linkedAlbum?.Slug,
            AlbumTitle = linkedAlbum?.Title,
            Title = video.Title,
            Slug = video.Slug,
            CoupleName = video.CoupleName,
            Location = video.Location,
            ShootDate = video.ShootDate,
            Description = video.Description,
            VideoSource = video.VideoSource,
            VideoUrl = video.VideoUrl,
            EmbedId = video.EmbedId,
            ThumbnailUrl = video.ThumbnailUrl,
            DurationSeconds = video.DurationSeconds,
            ViewCount = video.ViewCount,
            IsFeatured = video.IsFeatured,
            CreatedAt = video.CreatedAt,
            LinkedAlbum = linkedAlbum,
            RelatedVideos = related
        };
    }
}
