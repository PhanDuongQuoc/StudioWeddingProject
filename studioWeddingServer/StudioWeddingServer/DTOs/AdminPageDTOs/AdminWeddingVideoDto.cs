namespace StudioWeddingServer.DTOs.AdminPageDTOs;

public class AdminVideoCategoryRowDto
{
    public long CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public int DisplayOrder { get; set; }
    public int VideoCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AdminWeddingVideoRowDto
{
    public long VideoId { get; set; }
    public long CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public long? AlbumId { get; set; }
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
    public bool IsActive { get; set; }
    public int DisplayOrder { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class SaveVideoCategoryRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Slug { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public int DisplayOrder { get; set; }
}

public class SaveWeddingVideoRequest
{
    public long CategoryId { get; set; }
    public long? AlbumId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Slug { get; set; }
    public string? CoupleName { get; set; }
    public string? Location { get; set; }
    public DateOnly? ShootDate { get; set; }
    public string? Description { get; set; }
    public string VideoSource { get; set; } = "YOUTUBE";
    public string VideoUrl { get; set; } = string.Empty;
    public string? EmbedId { get; set; }
    public string? ThumbnailUrl { get; set; }
    public int DurationSeconds { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsActive { get; set; } = true;
    public int DisplayOrder { get; set; }
}

public class AdminAlbumOptionDto
{
    public long AlbumId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
}
