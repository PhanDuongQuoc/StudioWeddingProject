namespace StudioWeddingServer.DTOs.UserPageDTOs.WeddingTemplateDTOs;

public class WeddingTemplateItemDto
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
    public int DisplayOrder { get; set; }
    public string DefaultConfigJson { get; set; } = "{}";
}

public class CoupleWeddingSummaryDto
{
    public long WeddingId { get; set; }
    public long TemplateId { get; set; }
    public string TemplateName { get; set; } = string.Empty;
    public string TemplateKey { get; set; } = string.Empty;
    public long? BookingId { get; set; }
    public string? BookingCode { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string GroomName { get; set; } = string.Empty;
    public string BrideName { get; set; } = string.Empty;
    public DateOnly? EventDate { get; set; }
    public string? VenueName { get; set; }
    public string? CoverImageUrl { get; set; }
    public string Status { get; set; } = "DRAFT";
    public int ViewCount { get; set; }
    public int RsvpCount { get; set; }
    public int TotalAttendingGuests { get; set; }
    public int WishCount { get; set; }
    public DateTime? PublishedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class CoupleWeddingDetailDto : CoupleWeddingSummaryDto
{
    public string? VenueAddress { get; set; }
    public string? MusicUrl { get; set; }
    public string ContentJson { get; set; } = "{}";
}

public class CreateCoupleWeddingRequest
{
    public long TemplateId { get; set; }
    public long? BookingId { get; set; }
    public string? Slug { get; set; }
    public string Title { get; set; } = string.Empty;
    public string GroomName { get; set; } = string.Empty;
    public string BrideName { get; set; } = string.Empty;
    public DateOnly? EventDate { get; set; }
    public string? VenueName { get; set; }
    public string? VenueAddress { get; set; }
    public string? CoverImageUrl { get; set; }
    public string? MusicUrl { get; set; }
    public string? ContentJson { get; set; }
    public string? Status { get; set; }
}

public class UpdateCoupleWeddingRequest
{
    public long TemplateId { get; set; }
    public long? BookingId { get; set; }
    public string? Slug { get; set; }
    public string Title { get; set; } = string.Empty;
    public string GroomName { get; set; } = string.Empty;
    public string BrideName { get; set; } = string.Empty;
    public DateOnly? EventDate { get; set; }
    public string? VenueName { get; set; }
    public string? VenueAddress { get; set; }
    public string? CoverImageUrl { get; set; }
    public string? MusicUrl { get; set; }
    public string? ContentJson { get; set; }
    public string? Status { get; set; }
}

public class PublicWeddingInvitationDto
{
    public long WeddingId { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string TemplateKey { get; set; } = string.Empty;
    public string TemplateName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string GroomName { get; set; } = string.Empty;
    public string BrideName { get; set; } = string.Empty;
    public DateOnly? EventDate { get; set; }
    public string? VenueName { get; set; }
    public string? VenueAddress { get; set; }
    public string? CoverImageUrl { get; set; }
    public string? MusicUrl { get; set; }
    public string ContentJson { get; set; } = "{}";
    public int ViewCount { get; set; }
    public List<WeddingWishItemDto> Wishes { get; set; } = new();
}

public class SubmitWeddingRsvpRequest
{
    public string GuestName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string GuestSide { get; set; } = "BOTH";
    public string AttendanceStatus { get; set; } = "ATTENDING";
    public int GuestCount { get; set; } = 1;
    public string? Note { get; set; }
}

public class WeddingRsvpItemDto
{
    public long RsvpId { get; set; }
    public string GuestName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string GuestSide { get; set; } = "BOTH";
    public string AttendanceStatus { get; set; } = "ATTENDING";
    public int GuestCount { get; set; }
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class SubmitWeddingWishRequest
{
    public string GuestName { get; set; } = string.Empty;
    public string? Relationship { get; set; }
    public string Message { get; set; } = string.Empty;
}

public class WeddingWishItemDto
{
    public long WishId { get; set; }
    public string GuestName { get; set; } = string.Empty;
    public string? Relationship { get; set; }
    public string Message { get; set; } = string.Empty;
    public bool IsVisible { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ToggleWishVisibilityRequest
{
    public bool IsVisible { get; set; }
}

public class CoupleWeddingGuestsDashboardDto
{
    public long WeddingId { get; set; }
    public string Slug { get; set; } = string.Empty;
    public int TotalRsvpSubmissions { get; set; }
    public int AttendingCount { get; set; }
    public int DeclinedCount { get; set; }
    public int MaybeCount { get; set; }
    public int TotalExpectedGuests { get; set; }
    public int GroomSideGuests { get; set; }
    public int BrideSideGuests { get; set; }
    public int BothSideGuests { get; set; }
    public List<WeddingRsvpItemDto> Rsvps { get; set; } = new();
    public List<WeddingWishItemDto> Wishes { get; set; } = new();
}

public class UserStudioPhotoOptionDto
{
    public long PhotoId { get; set; }
    public long AlbumId { get; set; }
    public string AlbumTitle { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string? Caption { get; set; }
}
