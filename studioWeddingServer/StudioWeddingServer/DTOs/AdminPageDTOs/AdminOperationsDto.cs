using System.ComponentModel.DataAnnotations;

namespace StudioWeddingServer.DTOs.AdminPageDTOs;

public class UpdateBookingStatusRequest
{
    [Required]
    public string Status { get; set; } = string.Empty; // PENDING | CONFIRMED | IN_PROGRESS | COMPLETED | CANCELLED
    public string? Note { get; set; }
}

public class UpdateBookingAdjustmentRequest
{
    [Range(0, 10000000000)]
    public decimal DiscountAmount { get; set; }

    [Range(0, 10000000000)]
    public decimal? DepositAmount { get; set; }

    public DateOnly? EventDate { get; set; }
    public string? Note { get; set; }
}

public class AdminPaymentRowDto
{
    public long PaymentId { get; set; }
    public long BookingId { get; set; }
    public string BookingCode { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
    public string? TransactionCode { get; set; }
    public DateTime? PaymentDate { get; set; }
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AdminRecordPaymentRequest
{
    [Required]
    public string BookingCode { get; set; } = string.Empty;

    [Range(1000, 10000000000)]
    public decimal Amount { get; set; }

    [Required]
    public string PaymentMethod { get; set; } = "CASH";

    public string PaymentStatus { get; set; } = "PAID";
    public string? TransactionCode { get; set; }
    public string? Note { get; set; }
}

public class UpdatePaymentStatusRequest
{
    [Required]
    public string PaymentStatus { get; set; } = string.Empty; // PENDING | PAID | FAILED | REFUNDED
    public string? Note { get; set; }
}

public class AdminReviewRowDto
{
    public long ReviewId { get; set; }
    public long BookingId { get; set; }
    public string BookingCode { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public short Rating { get; set; }
    public string? Title { get; set; }
    public string? Comment { get; set; }
    public bool IsApproved { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<string> BookedItems { get; set; } = new();
}

public class UpdateReviewApprovalRequest
{
    public bool IsApproved { get; set; }
}

public class AdminCustomerRowDto
{
    public long CustomerId { get; set; }
    public Guid? UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Address { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? Note { get; set; }
    public int TotalBookings { get; set; }
    public decimal TotalSpent { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AdminContactRowDto
{
    public long ContactRequestId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Subject { get; set; }
    public string Message { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? HandledByName { get; set; }
    public DateTime? HandledAt { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UpdateContactStatusRequest
{
    [Required]
    public string Status { get; set; } = string.Empty; // NEW | CONTACTED | IN_PROGRESS | RESOLVED | CLOSED
}

public class PagedAdminResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public List<T> Items { get; set; } = new();
    public int TotalItems { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
}
