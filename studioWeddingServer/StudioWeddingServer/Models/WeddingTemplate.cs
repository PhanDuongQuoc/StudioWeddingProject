using System;
using System.Collections.Generic;

namespace StudioWeddingServer.Models;

public partial class WeddingTemplate
{
    public long TemplateId { get; set; }

    public string Name { get; set; } = null!;

    public string TemplateKey { get; set; } = null!;

    public string Category { get; set; } = null!;

    public string? Description { get; set; }

    public string? PreviewImageUrl { get; set; }

    public decimal Price { get; set; }

    public bool IsFreeWithVip { get; set; }

    public bool IsFeatured { get; set; }

    public bool IsActive { get; set; }

    public int DisplayOrder { get; set; }

    public string DefaultConfigJson { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<CoupleWedding> CoupleWeddings { get; set; } = new List<CoupleWedding>();
}
