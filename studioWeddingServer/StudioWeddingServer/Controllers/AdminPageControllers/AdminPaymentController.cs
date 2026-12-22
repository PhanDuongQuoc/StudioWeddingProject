using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudioWeddingServer.DTOs.AdminPageDTOs;
using StudioWeddingServer.Models;

namespace StudioWeddingServer.Controllers.AdminPageControllers;

[ApiController]
[Route("api/admin/payment")]
[Authorize(Roles = "ADMIN,STAFF,Admin,Staff")]
public class AdminPaymentController : ControllerBase
{
    private static readonly HashSet<string> ValidMethods = new(StringComparer.OrdinalIgnoreCase)
    {
        "CASH", "BANK_TRANSFER", "CARD", "MOMO", "VNPAY", "OTHER"
    };

    private static readonly HashSet<string> ValidStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "PENDING", "PAID", "FAILED", "REFUNDED"
    };

    private readonly StudioWeddingDbContext _context;

    public AdminPaymentController(StudioWeddingDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<PagedAdminResponse<AdminPaymentRowDto>>> GetPayments(
        [FromQuery] string? search = null,
        [FromQuery] string? status = null,
        [FromQuery] string? method = null,
        [FromQuery] string? sortBy = "createdAt",
        [FromQuery] string? sortDir = "desc",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 15)
    {
        if (page < 1) page = 1;
        if (pageSize <= 0 || pageSize > 50) pageSize = 15;

        var query = _context.Payments
            .AsNoTracking()
            .Include(p => p.Booking)
                .ThenInclude(b => b.Customer)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) && status.ToUpper() != "ALL")
        {
            var st = status.Trim().ToUpper();
            query = query.Where(p => p.PaymentStatus == st);
        }

        if (!string.IsNullOrWhiteSpace(method) && method.ToUpper() != "ALL")
        {
            var m = method.Trim().ToUpper();
            query = query.Where(p => p.PaymentMethod == m);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(p =>
                p.Booking.BookingCode.ToLower().Contains(term) ||
                p.Booking.Customer.FullName.ToLower().Contains(term) ||
                p.Booking.Customer.Phone.ToLower().Contains(term) ||
                (p.TransactionCode != null && p.TransactionCode.ToLower().Contains(term)));
        }

        var totalItems = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

        bool asc = string.Equals(sortDir, "asc", StringComparison.OrdinalIgnoreCase);
        query = (sortBy?.Trim().ToLower()) switch
        {
            "transactioncode" => asc ? query.OrderBy(p => p.TransactionCode) : query.OrderByDescending(p => p.TransactionCode),
            "bookingcode" => asc ? query.OrderBy(p => p.Booking.BookingCode) : query.OrderByDescending(p => p.Booking.BookingCode),
            "customername" => asc ? query.OrderBy(p => p.Booking.Customer.FullName) : query.OrderByDescending(p => p.Booking.Customer.FullName),
            "amount" => asc ? query.OrderBy(p => p.Amount) : query.OrderByDescending(p => p.Amount),
            "paymentmethod" => asc ? query.OrderBy(p => p.PaymentMethod) : query.OrderByDescending(p => p.PaymentMethod),
            "paymentstatus" => asc ? query.OrderBy(p => p.PaymentStatus) : query.OrderByDescending(p => p.PaymentStatus),
            _ => asc ? query.OrderBy(p => p.CreatedAt) : query.OrderByDescending(p => p.CreatedAt)
        };

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new AdminPaymentRowDto
            {
                PaymentId = p.PaymentId,
                BookingId = p.BookingId,
                BookingCode = p.Booking.BookingCode,
                CustomerName = p.Booking.Customer.FullName,
                CustomerPhone = p.Booking.Customer.Phone,
                Amount = p.Amount,
                PaymentMethod = p.PaymentMethod,
                PaymentStatus = p.PaymentStatus,
                TransactionCode = p.TransactionCode,
                PaymentDate = p.PaymentDate,
                Note = p.Note,
                CreatedAt = p.CreatedAt
            })
            .ToListAsync();

        return Ok(new PagedAdminResponse<AdminPaymentRowDto>
        {
            Success = true,
            Message = "Thành công.",
            Items = items,
            TotalItems = totalItems,
            Page = page,
            PageSize = pageSize,
            TotalPages = totalPages
        });
    }

    [HttpPost("record")]
    public async Task<IActionResult> RecordPayment([FromBody] AdminRecordPaymentRequest request)
    {
        var method = request.PaymentMethod.Trim().ToUpper();
        var status = request.PaymentStatus.Trim().ToUpper();
        if (!ValidMethods.Contains(method) || !ValidStatuses.Contains(status))
        {
            return BadRequest(new { success = false, message = "Phương thức hoặc trạng thái thanh toán không hợp lệ." });
        }

        var code = request.BookingCode.Trim().ToUpper();
        var booking = await _context.Bookings
            .Include(b => b.Payments)
            .FirstOrDefaultAsync(b => b.BookingCode.ToUpper() == code);

        if (booking == null)
        {
            return NotFound(new { success = false, message = "Không tìm thấy mã đơn đặt lịch." });
        }

        if (booking.Status == "CANCELLED")
        {
            return BadRequest(new { success = false, message = "Đơn đã hủy, không thể ghi nhận thanh toán." });
        }

        var now = DateTime.UtcNow;
        var payment = new Payment
        {
            BookingId = booking.BookingId,
            Amount = request.Amount,
            PaymentMethod = method,
            PaymentStatus = status,
            TransactionCode = string.IsNullOrWhiteSpace(request.TransactionCode)
                ? $"ADM-{now:yyyyMMddHHmmss}-{Random.Shared.Next(100, 999)}"
                : request.TransactionCode.Trim(),
            PaymentDate = status == "PAID" ? now : null,
            Note = string.IsNullOrWhiteSpace(request.Note) ? "Thu trực tiếp tại Studio" : request.Note.Trim(),
            CreatedAt = now
        };

        _context.Payments.Add(payment);
        booking.Payments.Add(payment);

        if (status == "PAID" && booking.Status == "PENDING")
        {
            var paidTotal = booking.Payments.Where(p => p.PaymentStatus == "PAID").Sum(p => p.Amount);
            if (paidTotal >= booking.DepositAmount)
            {
                booking.Status = "CONFIRMED";
                booking.UpdatedAt = now;
            }
        }

        await _context.SaveChangesAsync();

        return Ok(new { success = true, message = "Ghi nhận giao dịch thanh toán thành công!" });
    }

    [HttpPut("{paymentId:long}/status")]
    public async Task<IActionResult> UpdateStatus(long paymentId, [FromBody] UpdatePaymentStatusRequest request)
    {
        var nextStatus = request.PaymentStatus?.Trim().ToUpper() ?? string.Empty;
        if (!ValidStatuses.Contains(nextStatus))
        {
            return BadRequest(new { success = false, message = "Trạng thái thanh toán không hợp lệ." });
        }

        var payment = await _context.Payments
            .Include(p => p.Booking)
                .ThenInclude(b => b.Payments)
            .FirstOrDefaultAsync(p => p.PaymentId == paymentId);

        if (payment == null)
        {
            return NotFound(new { success = false, message = "Không tìm thấy giao dịch thanh toán." });
        }

        var now = DateTime.UtcNow;
        payment.PaymentStatus = nextStatus;
        if (nextStatus == "PAID" && payment.PaymentDate == null)
        {
            payment.PaymentDate = now;
        }
        if (!string.IsNullOrWhiteSpace(request.Note))
        {
            payment.Note = request.Note.Trim();
        }

        if (nextStatus == "PAID" && payment.Booking.Status == "PENDING")
        {
            var paidTotal = payment.Booking.Payments.Where(p => p.PaymentStatus == "PAID").Sum(p => p.Amount);
            if (paidTotal >= payment.Booking.DepositAmount)
            {
                payment.Booking.Status = "CONFIRMED";
                payment.Booking.UpdatedAt = now;
            }
        }

        await _context.SaveChangesAsync();

        return Ok(new { success = true, message = "Cập nhật trạng thái thanh toán thành công!" });
    }
}
