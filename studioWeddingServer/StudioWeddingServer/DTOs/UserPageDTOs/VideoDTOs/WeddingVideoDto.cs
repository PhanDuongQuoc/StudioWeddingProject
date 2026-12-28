namespace StudioWeddingServer.DTOs.UserPageDTOs.VideoDTOs;

public class VideoCategoryDto
{
    public long CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int VideoCount { get; set; }
}

public class WeddingVideoCardDto
{
    public long VideoId { get; set; }
    public long CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string CategorySlug { get; set; } = string.Empty;
    public long? AlbumId { get; set; }
    public string? AlbumSlug { get; set; }
    public string? AlbumTitle { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? CoupleName { get; set; }
    public string? Location { get; set; }
    public DateOnly? ShootDate { get; set; }
    public string? Description { get; set; }
    public string VideoSource { get; set; } = "YOUTUBE";
    public string VideoUrl { get; set; } = string.Empty;
    public string? EmbedId { get; set; }
    public string? ThumbnailUrl { get; set; }
    public int DurationSeconds { get; set; }
    public int ViewCount { get; set; }
    public bool IsFeatured { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class LinkedAlbumSummaryDto
{
    public long AlbumId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? CoverImageUrl { get; set; }
    public int PhotoCount { get; set; }
}

public class WeddingVideoDetailDto : WeddingVideoCardDto
{
    public LinkedAlbumSummaryDto? LinkedAlbum { get; set; }
    public List<WeddingVideoCardDto> RelatedVideos { get; set; } = new();
}
