using System;
using System.Collections.Generic;

namespace StudioWeddingServer.Models;

public partial class WeddingWish
{
    public long WishId { get; set; }

    public long WeddingId { get; set; }

    public string GuestName { get; set; } = null!;

    public string? Relationship { get; set; }

    public string Message { get; set; } = null!;

    public bool IsVisible { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual CoupleWedding Wedding { get; set; } = null!;
}
