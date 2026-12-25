using System;
using System.Collections.Generic;

namespace StudioWeddingServer.Models;

public partial class CoupleWedding
{
    public long WeddingId { get; set; }

    public Guid UserId { get; set; }

    public long? BookingId { get; set; }

    public long TemplateId { get; set; }

    public string Slug { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string GroomName { get; set; } = null!;

    public string BrideName { get; set; } = null!;

    public DateOnly? EventDate { get; set; }

    public string? VenueName { get; set; }

    public string? VenueAddress { get; set; }

    public string? CoverImageUrl { get; set; }

    public string? MusicUrl { get; set; }

    public string ContentJson { get; set; } = null!;

    public string Status { get; set; } = null!;

    public int ViewCount { get; set; }

    public DateTime? PublishedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Booking? Booking { get; set; }

    public virtual WeddingTemplate Template { get; set; } = null!;

    public virtual User User { get; set; } = null!;

    public virtual ICollection<WeddingRsvp> WeddingRsvps { get; set; } = new List<WeddingRsvp>();

    public virtual ICollection<WeddingWish> WeddingWishes { get; set; } = new List<WeddingWish>();
}
