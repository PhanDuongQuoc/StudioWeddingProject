using System;
using System.Collections.Generic;

namespace StudioWeddingServer.Models;

public partial class WeddingVideo
{
    public long VideoId { get; set; }

    public long CategoryId { get; set; }

    public long? AlbumId { get; set; }

    public string Title { get; set; } = null!;

    public string Slug { get; set; } = null!;

    public string? CoupleName { get; set; }

    public string? Location { get; set; }

    public DateOnly? ShootDate { get; set; }

    public string? Description { get; set; }

    public string VideoSource { get; set; } = null!;

    public string VideoUrl { get; set; } = null!;

    public string? EmbedId { get; set; }

    public string? ThumbnailUrl { get; set; }

    public int DurationSeconds { get; set; }

    public int ViewCount { get; set; }

    public bool IsFeatured { get; set; }

    public bool IsActive { get; set; }

    public int DisplayOrder { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Album? Album { get; set; }

    public virtual VideoCategory Category { get; set; } = null!;
}
