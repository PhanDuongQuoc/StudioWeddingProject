namespace StudioWeddingServer.DTOs.AdminPageDTOs;

public class AdminWeddingTemplateRowDto
{
    public long TemplateId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string TemplateKey { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? PreviewImageUrl { get; set; }
    public decimal Price { get; set; }
    public bool IsFreeWithVip { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsActive { get; set; }
    public int DisplayOrder { get; set; }
    public string DefaultConfigJson { get; set; } = "{}";
    public int UsageCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class UpsertAdminWeddingTemplateRequest
{
    public string Name { get; set; } = string.Empty;
    public string TemplateKey { get; set; } = string.Empty;
    public string Category { get; set; } = "Vintage Sài Gòn";
    public string? Description { get; set; }
    public string? PreviewImageUrl { get; set; }
    public decimal Price { get; set; }
    public bool IsFreeWithVip { get; set; } = true;
    public bool IsFeatured { get; set; }
    public bool IsActive { get; set; } = true;
    public int DisplayOrder { get; set; }
    public string? DefaultConfigJson { get; set; }
}

public class AdminCoupleWeddingRowDto
{
    public long WeddingId { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string GroomName { get; set; } = string.Empty;
    public string BrideName { get; set; } = string.Empty;
    public DateOnly? EventDate { get; set; }
    public string TemplateName { get; set; } = string.Empty;
    public string TemplateKey { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public string OwnerEmail { get; set; } = string.Empty;
    public string? BookingCode { get; set; }
    public string Status { get; set; } = "DRAFT";
    public int ViewCount { get; set; }
    public int RsvpCount { get; set; }
    public int WishCount { get; set; }
    public DateTime? PublishedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class UpdateCoupleWeddingStatusRequest
{
    public string Status { get; set; } = string.Empty;
}
