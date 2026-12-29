using System;
using System.Collections.Generic;

namespace StudioWeddingServer.Models;

public partial class WeddingRsvp
{
    public long RsvpId { get; set; }

    public long WeddingId { get; set; }

    public string GuestName { get; set; } = null!;

    public string? Phone { get; set; }

    public string GuestSide { get; set; } = null!;

    public string AttendanceStatus { get; set; } = null!;

    public int GuestCount { get; set; }

    public string? Note { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual CoupleWedding Wedding { get; set; } = null!;
}
