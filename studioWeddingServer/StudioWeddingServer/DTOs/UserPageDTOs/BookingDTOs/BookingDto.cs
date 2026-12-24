using System.ComponentModel.DataAnnotations;

namespace StudioWeddingServer.DTOs.UserPageDTOs.BookingDTOs;

public class CreateBookingItemRequest
{
    public long? PackageId { get; set; }
    public long? ServiceId { get; set; }

    [Range(1, 50, ErrorMessage = "Số lượng phải từ 1 đến 50")]
    public int Quantity { get; set; } = 1;
}

public class CreateBookingRequest
{
    [Required(ErrorMessage = "Vui lòng nhập họ và tên")]
    [MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
    [MaxLength(20)]
    public string Phone { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
    [MaxLength(255)]
    public string? Email { get; set; }

    public string? Address { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn ngày dự kiến tổ chức / chụp ảnh")]
    public DateOnly EventDate { get; set; }

    public string? Note { get; set; }

    [Required]
    [MinLength(1, ErrorMessage = "Vui lòng chọn ít nhất một gói cưới hoặc dịch vụ")]
    public List<CreateBookingItemRequest> Items { get; set; } = new();
}

public class CancelBookingRequest
{
    public string? Reason { get; set; }
}

public class BookingItemDto
{
    public long BookingItemId { get; set; }
    public long? PackageId { get; set; }
    public long? ServiceId { get; set; }
    public string ItemType { get; set; } = string.Empty; // PACKAGE | SERVICE
    public string ItemName { get; set; } = string.Empty;
    public string? Slug { get; set; }
    public string? ImageUrl { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
}

public class BookingPaymentBriefDto
{
    public long PaymentId { get; set; }
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
    public string? TransactionCode { get; set; }
    public DateTime? PaymentDate { get; set; }
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class BookingReviewBriefDto
{
    public long ReviewId { get; set; }
    public short Rating { get; set; }
    public string? Title { get; set; }
    public string? Comment { get; set; }
    public bool IsApproved { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class BookingDetailDto
{
    public long BookingId { get; set; }
    public string BookingCode { get; set; } = string.Empty;
    public DateTime BookingDate { get; set; }
    public DateOnly? EventDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal Subtotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal DepositAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal RemainingAmount { get; set; }
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; }

    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public string? CustomerEmail { get; set; }
    public string? CustomerAddress { get; set; }

    public bool CanCancel { get; set; }
    public bool CanReview { get; set; }
    public bool CanPay { get; set; }

    public List<BookingItemDto> Items { get; set; } = new();
    public List<BookingPaymentBriefDto> Payments { get; set; } = new();
    public BookingReviewBriefDto? Review { get; set; }
}

public class BookingActionResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public BookingDetailDto? Booking { get; set; }
}

public class BookingListResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public List<BookingDetailDto> Items { get; set; } = new();
    public int TotalItems { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
}

public class DateAvailabilityDto
{
    public DateOnly Date { get; set; }
    public int BookingCount { get; set; }
    public string Status { get; set; } = "AVAILABLE"; // AVAILABLE | LIMITED | FULL
}

public class MonthAvailabilityResponse
{
    public bool Success { get; set; }
    public int Year { get; set; }
    public int Month { get; set; }
    public int MaxBookingsPerDay { get; set; } = 3;
    public List<DateAvailabilityDto> Dates { get; set; } = new();
}
