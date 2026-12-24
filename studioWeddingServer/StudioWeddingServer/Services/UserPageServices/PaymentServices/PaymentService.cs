using Microsoft.EntityFrameworkCore;
using StudioWeddingServer.DTOs.UserPageDTOs.PaymentDTOs;
using StudioWeddingServer.Models;

namespace StudioWeddingServer.Services.UserPageServices.PaymentServices;

public class PaymentService : IPaymentService
{
    private static readonly HashSet<string> AllowedMethods = new(StringComparer.OrdinalIgnoreCase)
    {
        "CASH", "BANK_TRANSFER", "CARD", "MOMO", "VNPAY", "OTHER"
    };

    private const string BankCode = "MB";
    private const string BankName = "Ngân hàng TMCP Quân Đội (MB Bank)";
    private const string AccountNumber = "0901234567";
    private const string AccountName = "HY SU WEDDING STUDIO";

    private readonly StudioWeddingDbContext _context;

    public PaymentService(StudioWeddingDbContext context)
    {
        _context = context;
    }

    public async Task<PaymentSummaryResponse> GetBookingPaymentSummaryAsync(string bookingCode, Guid? userId, string? phone)
    {
        var booking = await FindAuthorizedBookingAsync(bookingCode, userId, phone, asNoTracking: true);
        if (booking == null)
        {
            return new PaymentSummaryResponse
            {
                Success = false,
                Message = "Không tìm thấy đơn đặt lịch hoặc bạn không có quyền xem thông tin thanh toán."
            };
        }

        return new PaymentSummaryResponse
        {
            Success = true,
            Message = "Thành công.",
            Summary = BuildSummary(booking)
        };
    }

    public async Task<CreatePaymentResponse> CreatePaymentAsync(Guid? userId, CreatePaymentRequest request)
    {
        var method = request.PaymentMethod.Trim().ToUpper();
        if (!AllowedMethods.Contains(method))
        {
            return new CreatePaymentResponse
            {
                Success = false,
                Message = "Phương thức thanh toán không hợp lệ."
            };
        }

        if (request.Amount <= 0)
        {
            return new CreatePaymentResponse
            {
                Success = false,
                Message = "Số tiền thanh toán phải lớn hơn 0."
            };
        }

        var booking = await FindAuthorizedBookingAsync(request.BookingCode, userId, request.Phone, asNoTracking: false);
        if (booking == null)
        {
            return new CreatePaymentResponse
            {
                Success = false,
                Message = "Không tìm thấy đơn đặt lịch hoặc thông tin xác thực không khớp."
            };
        }

        if (booking.Status == "CANCELLED")
        {
            return new CreatePaymentResponse
            {
                Success = false,
                Message = "Đơn đặt lịch đã bị hủy, không thể tạo giao dịch thanh toán."
            };
        }

        var paidAmount = booking.Payments.Where(p => p.PaymentStatus == "PAID").Sum(p => p.Amount);
        var remainingAmount = Math.Max(0m, booking.TotalAmount - paidAmount);

        if (remainingAmount <= 0)
        {
            return new CreatePaymentResponse
            {
                Success = false,
                Message = "Đơn đặt lịch này đã được thanh toán đủ."
            };
        }

        if (request.Amount > remainingAmount)
        {
            return new CreatePaymentResponse
            {
                Success = false,
                Message = $"Số tiền thanh toán ({request.Amount:N0} ₫) vượt quá số tiền còn lại ({remainingAmount:N0} ₫)."
            };
        }

        var now = DateTime.UtcNow;
        var txCode = $"PAY-{now:yyyyMMddHHmmss}-{Random.Shared.Next(1000, 9999)}";

        var payment = new Payment
        {
            BookingId = booking.BookingId,
            Amount = request.Amount,
            PaymentMethod = method,
            PaymentStatus = "PENDING",
            TransactionCode = txCode,
            PaymentDate = null,
            Note = string.IsNullOrWhiteSpace(request.Note)
                ? $"Thanh toán đơn {booking.BookingCode}"
                : request.Note.Trim(),
            CreatedAt = now
        };

        _context.Payments.Add(payment);
        await _context.SaveChangesAsync();

        booking.Payments.Add(payment);
        var summary = BuildSummary(booking, request.Amount);

        return new CreatePaymentResponse
        {
            Success = true,
            Message = "Tạo yêu cầu thanh toán thành công! Vui lòng hoàn tất chuyển khoản theo hướng dẫn.",
            Payment = MapRecord(payment),
            BankTransferInfo = summary.BankTransferInfo,
            Summary = summary
        };
    }

    public async Task<PaymentSummaryResponse> ConfirmDemoPaymentAsync(long paymentId, Guid? userId, string? phone)
    {
        var payment = await _context.Payments
            .Include(p => p.Booking)
                .ThenInclude(b => b.Customer)
            .Include(p => p.Booking)
                .ThenInclude(b => b.Payments)
            .FirstOrDefaultAsync(p => p.PaymentId == paymentId);

        if (payment == null)
        {
            return new PaymentSummaryResponse
            {
                Success = false,
                Message = "Không tìm thấy giao dịch thanh toán."
            };
        }

        var booking = payment.Booking;
        bool isAuthorized =
            (userId.HasValue && booking.Customer.UserId == userId.Value) ||
            (!string.IsNullOrWhiteSpace(phone) && booking.Customer.Phone == phone.Trim());

        if (!isAuthorized)
        {
            return new PaymentSummaryResponse
            {
                Success = false,
                Message = "Bạn không có quyền xác nhận giao dịch này."
            };
        }

        if (payment.PaymentStatus != "PENDING")
        {
            return new PaymentSummaryResponse
            {
                Success = false,
                Message = "Giao dịch này không còn ở trạng thái Chờ thanh toán."
            };
        }

        var now = DateTime.UtcNow;
        payment.PaymentStatus = "PAID";
        payment.PaymentDate = now;

        var totalPaid = booking.Payments
            .Where(p => p.PaymentStatus == "PAID")
            .Sum(p => p.Amount);

        if (booking.Status == "PENDING" && totalPaid >= booking.DepositAmount)
        {
            booking.Status = "CONFIRMED";
            booking.UpdatedAt = now;
        }

        await _context.SaveChangesAsync();

        return new PaymentSummaryResponse
        {
            Success = true,
            Message = booking.Status == "CONFIRMED"
                ? "Xác nhận thanh toán thành công! Đơn đặt lịch của bạn đã được chuyển sang trạng thái Đã xác nhận."
                : "Xác nhận thanh toán thành công!",
            Summary = BuildSummary(booking)
        };
    }

    private async Task<Booking?> FindAuthorizedBookingAsync(string bookingCode, Guid? userId, string? phone, bool asNoTracking)
    {
        if (string.IsNullOrWhiteSpace(bookingCode)) return null;

        var code = bookingCode.Trim().ToUpper();
        IQueryable<Booking> query = _context.Bookings
            .Include(b => b.Customer)
            .Include(b => b.Payments);

        if (asNoTracking)
        {
            query = query.AsNoTracking();
        }

        var booking = await query.FirstOrDefaultAsync(b => b.BookingCode.ToUpper() == code);
        if (booking == null) return null;

        bool matchesUser = userId.HasValue && booking.Customer.UserId == userId.Value;
        bool matchesPhone = !string.IsNullOrWhiteSpace(phone) && booking.Customer.Phone == phone.Trim();

        return (matchesUser || matchesPhone) ? booking : null;
    }

    private static BookingPaymentSummaryDto BuildSummary(Booking booking, decimal? overrideQrAmount = null)
    {
        var paidAmount = booking.Payments
            .Where(p => p.PaymentStatus == "PAID")
            .Sum(p => p.Amount);

        var remaining = Math.Max(0m, booking.TotalAmount - paidAmount);
        var defaultNextAmount = paidAmount < booking.DepositAmount
            ? Math.Max(0m, booking.DepositAmount - paidAmount)
            : remaining;

        var qrAmount = overrideQrAmount ?? defaultNextAmount;
        var transferContent = $"{booking.BookingCode} COC CUOI";
        var encodedAddInfo = Uri.EscapeDataString(transferContent);
        var encodedAccName = Uri.EscapeDataString(AccountName);
        var qrUrl = $"https://img.vietqr.io/image/{BankCode}-{AccountNumber}-compact2.png?amount={(long)qrAmount}&addInfo={encodedAddInfo}&accountName={encodedAccName}";

        return new BookingPaymentSummaryDto
        {
            BookingId = booking.BookingId,
            BookingCode = booking.BookingCode,
            BookingStatus = booking.Status,
            TotalAmount = booking.TotalAmount,
            DepositAmount = booking.DepositAmount,
            PaidAmount = paidAmount,
            RemainingAmount = remaining,
            IsDepositCompleted = paidAmount >= booking.DepositAmount,
            BankTransferInfo = new BankTransferInfoDto
            {
                BankCode = BankCode,
                BankName = BankName,
                AccountNumber = AccountNumber,
                AccountName = AccountName,
                TransferContent = transferContent,
                SuggestedAmount = qrAmount,
                QrImageUrl = qrUrl
            },
            Payments = booking.Payments
                .OrderByDescending(p => p.CreatedAt)
                .Select(MapRecord)
                .ToList()
        };
    }

    private static PaymentRecordDto MapRecord(Payment p) => new()
    {
        PaymentId = p.PaymentId,
        BookingId = p.BookingId,
        Amount = p.Amount,
        PaymentMethod = p.PaymentMethod,
        PaymentStatus = p.PaymentStatus,
        TransactionCode = p.TransactionCode,
        PaymentDate = p.PaymentDate,
        Note = p.Note,
        CreatedAt = p.CreatedAt
    };
}
