using System.ComponentModel.DataAnnotations;

namespace StudioWeddingServer.DTOs.UserPageDTOs.ReviewDTOs;

public class CreateReviewRequest
{
    [Required]
    public long BookingId { get; set; }

    [Range(1, 5, ErrorMessage = "Số sao đánh giá phải từ 1 đến 5")]
    public short Rating { get; set; }

    [MaxLength(200, ErrorMessage = "Tiêu đề tối đa 200 ký tự")]
    public string? Title { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập nội dung nhận xét")]
    [MinLength(10, ErrorMessage = "Nội dung nhận xét tối thiểu 10 ký tự")]
    public string Comment { get; set; } = string.Empty;
}

public class PublicReviewItemDto
{
    public long ReviewId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public short Rating { get; set; }
    public string? Title { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<string> BookedItemNames { get; set; } = new();
}

public class ReviewActionResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public PublicReviewItemDto? Review { get; set; }
}

public class RatingBreakdownDto
{
    public short Star { get; set; }
    public int Count { get; set; }
}

public class ReviewListResponseDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public double AverageRating { get; set; }
    public int TotalApprovedReviews { get; set; }
    public List<RatingBreakdownDto> RatingBreakdown { get; set; } = new();
    public List<PublicReviewItemDto> Items { get; set; } = new();
    public int TotalItems { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
}
