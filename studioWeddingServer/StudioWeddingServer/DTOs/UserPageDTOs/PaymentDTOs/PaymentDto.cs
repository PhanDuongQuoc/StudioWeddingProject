using System.ComponentModel.DataAnnotations;

namespace StudioWeddingServer.DTOs.UserPageDTOs.PaymentDTOs;

public class CreatePaymentRequest
{
    [Required]
    public string BookingCode { get; set; } = string.Empty;

    public string? Phone { get; set; }

    [Range(1000, 10000000000, ErrorMessage = "Số tiền thanh toán phải lớn hơn 0")]
    public decimal Amount { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn phương thức thanh toán")]
    public string PaymentMethod { get; set; } = "BANK_TRANSFER"; // CASH | BANK_TRANSFER | CARD | MOMO | VNPAY | OTHER

    public string? Note { get; set; }
}

public class ConfirmPaymentDemoRequest
{
    public string? Phone { get; set; }
}

public class BankTransferInfoDto
{
    public string BankCode { get; set; } = "MB";
    public string BankName { get; set; } = "Ngân hàng TMCP Quân Đội (MB Bank)";
    public string AccountNumber { get; set; } = "0901234567";
    public string AccountName { get; set; } = "HY SU WEDDING STUDIO";
    public string TransferContent { get; set; } = string.Empty;
    public decimal SuggestedAmount { get; set; }
    public string QrImageUrl { get; set; } = string.Empty;
}

public class PaymentRecordDto
{
    public long PaymentId { get; set; }
    public long BookingId { get; set; }
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
    public string? TransactionCode { get; set; }
    public DateTime? PaymentDate { get; set; }
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class BookingPaymentSummaryDto
{
    public long BookingId { get; set; }
    public string BookingCode { get; set; } = string.Empty;
    public string BookingStatus { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public decimal DepositAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal RemainingAmount { get; set; }
    public bool IsDepositCompleted { get; set; }
    public BankTransferInfoDto BankTransferInfo { get; set; } = new();
    public List<PaymentRecordDto> Payments { get; set; } = new();
}

public class PaymentSummaryResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public BookingPaymentSummaryDto? Summary { get; set; }
}

public class CreatePaymentResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public PaymentRecordDto? Payment { get; set; }
    public BankTransferInfoDto? BankTransferInfo { get; set; }
    public BookingPaymentSummaryDto? Summary { get; set; }
}
