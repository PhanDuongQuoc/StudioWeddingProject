using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudioWeddingServer.DTOs.AdminPageDTOs;
using StudioWeddingServer.DTOs.UserPageDTOs.BookingDTOs;
using StudioWeddingServer.Models;

namespace StudioWeddingServer.Controllers.AdminPageControllers;

[ApiController]
[Route("api/admin/booking")]
[Authorize(Roles = "ADMIN,STAFF,Admin,Staff")]
public class AdminBookingController : ControllerBase
{
    private static readonly HashSet<string> ValidStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "PENDING", "CONFIRMED", "IN_PROGRESS", "COMPLETED", "CANCELLED"
    };

    private readonly StudioWeddingDbContext _context;

    public AdminBookingController(StudioWeddingDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<PagedAdminResponse<BookingDetailDto>>> GetBookings(
        [FromQuery] string? search = null,
        [FromQuery] string? status = null,
        [FromQuery] DateOnly? eventFrom = null,
        [FromQuery] DateOnly? eventTo = null,
        [FromQuery] string? sortBy = "createdAt",
        [FromQuery] string? sortDir = "desc",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12)
    {
        if (page < 1) page = 1;
        if (pageSize <= 0 || pageSize > 50) pageSize = 12;

        var query = BuildDetailQuery();

        if (!string.IsNullOrWhiteSpace(status) && status.ToUpper() != "ALL")
        {
            var st = status.Trim().ToUpper();
            query = query.Where(b => b.Status == st);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(b =>
                b.BookingCode.ToLower().Contains(term) ||
                b.Customer.FullName.ToLower().Contains(term) ||
                b.Customer.Phone.ToLower().Contains(term));
        }

        if (eventFrom.HasValue)
        {
            query = query.Where(b => b.EventDate >= eventFrom.Value);
        }

        if (eventTo.HasValue)
        {
            query = query.Where(b => b.EventDate <= eventTo.Value);
        }

        var totalItems = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

        bool asc = string.Equals(sortDir, "asc", StringComparison.OrdinalIgnoreCase);
        query = (sortBy?.Trim().ToLower()) switch
        {
            "bookingcode" => asc ? query.OrderBy(b => b.BookingCode) : query.OrderByDescending(b => b.BookingCode),
            "bookingdate" => asc ? query.OrderBy(b => b.BookingDate) : query.OrderByDescending(b => b.BookingDate),
            "eventdate" => asc ? query.OrderBy(b => b.EventDate) : query.OrderByDescending(b => b.EventDate),
            "customername" => asc ? query.OrderBy(b => b.Customer.FullName) : query.OrderByDescending(b => b.Customer.FullName),
            "totalamount" => asc ? query.OrderBy(b => b.TotalAmount) : query.OrderByDescending(b => b.TotalAmount),
            "status" => asc ? query.OrderBy(b => b.Status) : query.OrderByDescending(b => b.Status),
            _ => asc ? query.OrderBy(b => b.CreatedAt) : query.OrderByDescending(b => b.CreatedAt)
        };

        var rows = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(new PagedAdminResponse<BookingDetailDto>
        {
            Success = true,
            Message = "Thành công.",
            Items = rows.Select(MapDetail).ToList(),
            TotalItems = totalItems,
            Page = page,
            PageSize = pageSize,
            TotalPages = totalPages
        });
    }

    [HttpGet("{bookingId:long}")]
    public async Task<ActionResult<BookingActionResponse>> GetById(long bookingId)
    {
        var booking = await BuildDetailQuery().FirstOrDefaultAsync(b => b.BookingId == bookingId);
        if (booking == null)
        {
            return NotFound(new BookingActionResponse { Success = false, Message = "Không tìm thấy đơn đặt lịch." });
        }

        return Ok(new BookingActionResponse
        {
            Success = true,
            Message = "Thành công.",
            Booking = MapDetail(booking)
        });
    }

    [HttpPut("{bookingId:long}/status")]
    public async Task<ActionResult<BookingActionResponse>> UpdateStatus(long bookingId, [FromBody] UpdateBookingStatusRequest request)
    {
        var nextStatus = request.Status?.Trim().ToUpper() ?? string.Empty;
        if (!ValidStatuses.Contains(nextStatus))
        {
            return BadRequest(new BookingActionResponse { Success = false, Message = "Trạng thái không hợp lệ." });
        }

        var booking = await _context.Bookings.FirstOrDefaultAsync(b => b.BookingId == bookingId);
        if (booking == null)
        {
            return NotFound(new BookingActionResponse { Success = false, Message = "Không tìm thấy đơn đặt lịch." });
        }

        booking.Status = nextStatus;
        if (!string.IsNullOrWhiteSpace(request.Note))
        {
            booking.Note = string.IsNullOrWhiteSpace(booking.Note)
                ? $"[Admin]: {request.Note.Trim()}"
                : $"{booking.Note}\n[Admin]: {request.Note.Trim()}";
        }
        booking.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        var refreshed = await BuildDetailQuery().FirstAsync(b => b.BookingId == bookingId);
        return Ok(new BookingActionResponse
        {
            Success = true,
            Message = "Cập nhật trạng thái đơn đặt lịch thành công!",
            Booking = MapDetail(refreshed)
        });
    }

    [HttpPut("{bookingId:long}/adjustment")]
    public async Task<ActionResult<BookingActionResponse>> AdjustBooking(long bookingId, [FromBody] UpdateBookingAdjustmentRequest request)
    {
        var booking = await _context.Bookings.FirstOrDefaultAsync(b => b.BookingId == bookingId);
        if (booking == null)
        {
            return NotFound(new BookingActionResponse { Success = false, Message = "Không tìm thấy đơn đặt lịch." });
        }

        if (request.DiscountAmount < 0 || request.DiscountAmount > booking.Subtotal)
        {
            return BadRequest(new BookingActionResponse
            {
                Success = false,
                Message = "Số tiền giảm giá không được âm hoặc lớn hơn tạm tính."
            });
        }

        booking.DiscountAmount = request.DiscountAmount;
        booking.TotalAmount = booking.Subtotal - booking.DiscountAmount;
        if (request.DepositAmount.HasValue && request.DepositAmount.Value >= 0)
        {
            booking.DepositAmount = Math.Min(request.DepositAmount.Value, booking.TotalAmount);
        }
        if (request.EventDate.HasValue)
        {
            booking.EventDate = request.EventDate.Value;
        }
        if (request.Note != null)
        {
            booking.Note = request.Note.Trim();
        }
        booking.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        var refreshed = await BuildDetailQuery().FirstAsync(b => b.BookingId == bookingId);
        return Ok(new BookingActionResponse
        {
            Success = true,
            Message = "Cập nhật thông tin đơn hàng thành công!",
            Booking = MapDetail(refreshed)
        });
    }

    private IQueryable<Booking> BuildDetailQuery()
    {
        return _context.Bookings
            .AsNoTracking()
            .Include(b => b.Customer)
            .Include(b => b.BookingItems)
                .ThenInclude(i => i.Package)
            .Include(b => b.BookingItems)
                .ThenInclude(i => i.Service)
            .Include(b => b.Payments)
            .Include(b => b.Review);
    }

    private static BookingDetailDto MapDetail(Booking booking)
    {
        var paidAmount = booking.Payments.Where(p => p.PaymentStatus == "PAID").Sum(p => p.Amount);
        var remaining = Math.Max(0m, booking.TotalAmount - paidAmount);

        return new BookingDetailDto
        {
            BookingId = booking.BookingId,
            BookingCode = booking.BookingCode,
            BookingDate = booking.BookingDate,
            EventDate = booking.EventDate,
            Status = booking.Status,
            Subtotal = booking.Subtotal,
            DiscountAmount = booking.DiscountAmount,
            TotalAmount = booking.TotalAmount,
            DepositAmount = booking.DepositAmount,
            PaidAmount = paidAmount,
            RemainingAmount = remaining,
            Note = booking.Note,
            CreatedAt = booking.CreatedAt,
            CustomerName = booking.Customer.FullName,
            CustomerPhone = booking.Customer.Phone,
            CustomerEmail = booking.Customer.Email,
            CustomerAddress = booking.Customer.Address,
            CanCancel = booking.Status == "PENDING",
            CanReview = booking.Status == "COMPLETED" && booking.Review == null,
            CanPay = booking.Status != "CANCELLED" && remaining > 0,
            Items = booking.BookingItems.Select(i => new BookingItemDto
            {
                BookingItemId = i.BookingItemId,
                PackageId = i.PackageId,
                ServiceId = i.ServiceId,
                ItemType = i.PackageId.HasValue ? "PACKAGE" : "SERVICE",
                ItemName = i.ItemName,
                Slug = i.Package?.Slug ?? i.Service?.Slug,
                ImageUrl = i.Package?.ImageUrl ?? i.Service?.ImageUrl,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                TotalPrice = i.TotalPrice
            }).ToList(),
            Payments = booking.Payments.OrderByDescending(p => p.CreatedAt).Select(p => new BookingPaymentBriefDto
            {
                PaymentId = p.PaymentId,
                Amount = p.Amount,
                PaymentMethod = p.PaymentMethod,
                PaymentStatus = p.PaymentStatus,
                TransactionCode = p.TransactionCode,
                PaymentDate = p.PaymentDate,
                Note = p.Note,
                CreatedAt = p.CreatedAt
            }).ToList(),
            Review = booking.Review == null
                ? null
                : new BookingReviewBriefDto
                {
                    ReviewId = booking.Review.ReviewId,
                    Rating = booking.Review.Rating,
                    Title = booking.Review.Title,
                    Comment = booking.Review.Comment,
                    IsApproved = booking.Review.IsApproved,
                    CreatedAt = booking.Review.CreatedAt
                }
        };
    }
}
