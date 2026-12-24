using Microsoft.EntityFrameworkCore;
using StudioWeddingServer.DTOs.UserPageDTOs.BookingDTOs;
using StudioWeddingServer.Models;

namespace StudioWeddingServer.Services.UserPageServices.BookingServices;

public class BookingService : IBookingService
{
    private const int MaxBookingsPerDay = 3;
    private const decimal DepositRate = 0.30m;
    private readonly StudioWeddingDbContext _context;

    public BookingService(StudioWeddingDbContext context)
    {
        _context = context;
    }

    public async Task<MonthAvailabilityResponse> GetMonthAvailabilityAsync(int year, int month)
    {
        if (year < 2020 || year > 2100) year = DateTime.UtcNow.Year;
        if (month < 1 || month > 12) month = DateTime.UtcNow.Month;

        var startDate = new DateOnly(year, month, 1);
        var endDate = startDate.AddMonths(1).AddDays(-1);

        var grouped = await _context.Bookings
            .AsNoTracking()
            .Where(b => b.EventDate != null
                        && b.EventDate >= startDate
                        && b.EventDate <= endDate
                        && b.Status != "CANCELLED")
            .GroupBy(b => b.EventDate!.Value)
            .Select(g => new
            {
                Date = g.Key,
                Count = g.Count()
            })
            .ToListAsync();

        var dates = grouped
            .OrderBy(x => x.Date)
            .Select(x => new DateAvailabilityDto
            {
                Date = x.Date,
                BookingCount = x.Count,
                Status = x.Count >= MaxBookingsPerDay
                    ? "FULL"
                    : x.Count >= MaxBookingsPerDay - 1
                        ? "LIMITED"
                        : "AVAILABLE"
            })
            .ToList();

        return new MonthAvailabilityResponse
        {
            Success = true,
            Year = year,
            Month = month,
            MaxBookingsPerDay = MaxBookingsPerDay,
            Dates = dates
        };
    }

    public async Task<BookingActionResponse> CreateBookingAsync(Guid? userId, CreateBookingRequest request)
    {
        if (request.Items == null || request.Items.Count == 0)
        {
            return new BookingActionResponse
            {
                Success = false,
                Message = "Vui lòng chọn ít nhất một gói cưới hoặc dịch vụ."
            };
        }

        var fullName = request.FullName.Trim();
        var phone = request.Phone.Trim();
        var email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim().ToLower();
        var address = string.IsNullOrWhiteSpace(request.Address) ? null : request.Address.Trim();
        var note = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim();

        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(phone))
        {
            return new BookingActionResponse
            {
                Success = false,
                Message = "Vui lòng nhập đầy đủ họ tên và số điện thoại."
            };
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        if (request.EventDate < today)
        {
            return new BookingActionResponse
            {
                Success = false,
                Message = "Ngày dự kiến sự kiện không thể nhỏ hơn ngày hiện tại."
            };
        }

        // Validate item constraints matching chk_booking_items_type
        foreach (var item in request.Items)
        {
            bool hasPackage = item.PackageId.HasValue;
            bool hasService = item.ServiceId.HasValue;
            if (hasPackage == hasService)
            {
                return new BookingActionResponse
                {
                    Success = false,
                    Message = "Mỗi hạng mục đặt lịch phải là Gói cưới hoặc Dịch vụ (không đồng thời cả hai)."
                };
            }

            if (item.Quantity <= 0)
            {
                return new BookingActionResponse
                {
                    Success = false,
                    Message = "Số lượng mỗi hạng mục phải lớn hơn 0."
                };
            }
        }

        // Merge duplicate items
        var packageQuantities = request.Items
            .Where(i => i.PackageId.HasValue)
            .GroupBy(i => i.PackageId!.Value)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Quantity));

        var serviceQuantities = request.Items
            .Where(i => i.ServiceId.HasValue)
            .GroupBy(i => i.ServiceId!.Value)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Quantity));

        var packages = packageQuantities.Count > 0
            ? await _context.Packages
                .AsNoTracking()
                .Where(p => packageQuantities.Keys.Contains(p.PackageId) && p.IsActive)
                .ToDictionaryAsync(p => p.PackageId)
            : new Dictionary<long, Package>();

        if (packages.Count != packageQuantities.Count)
        {
            return new BookingActionResponse
            {
                Success = false,
                Message = "Một hoặc nhiều gói cưới đã chọn không còn hoạt động."
            };
        }

        var services = serviceQuantities.Count > 0
            ? await _context.Services
                .AsNoTracking()
                .Where(s => serviceQuantities.Keys.Contains(s.ServiceId) && s.IsActive)
                .ToDictionaryAsync(s => s.ServiceId)
            : new Dictionary<long, Service>();

        if (services.Count != serviceQuantities.Count)
        {
            return new BookingActionResponse
            {
                Success = false,
                Message = "Một hoặc nhiều dịch vụ đã chọn không còn hoạt động."
            };
        }

        var now = DateTime.UtcNow;

        // Resolve or create Customer safely respecting uq_customers_phone
        Customer? customer = null;
        if (userId.HasValue)
        {
            customer = await _context.Customers.FirstOrDefaultAsync(c => c.UserId == userId.Value);
            var phoneOwner = await _context.Customers.FirstOrDefaultAsync(c => c.Phone == phone);

            if (phoneOwner != null && phoneOwner.UserId != null && phoneOwner.UserId != userId.Value)
            {
                return new BookingActionResponse
                {
                    Success = false,
                    Message = "Số điện thoại này đang được liên kết với tài khoản khác. Vui lòng kiểm tra lại."
                };
            }

            if (customer != null)
            {
                if (phoneOwner != null && phoneOwner.CustomerId != customer.CustomerId)
                {
                    return new BookingActionResponse
                    {
                        Success = false,
                        Message = "Số điện thoại này đã thuộc hồ sơ khách hàng khác."
                    };
                }

                customer.FullName = fullName;
                customer.Phone = phone;
                if (!string.IsNullOrWhiteSpace(email)) customer.Email = email;
                if (!string.IsNullOrWhiteSpace(address)) customer.Address = address;
                customer.UpdatedAt = now;
            }
            else if (phoneOwner != null && phoneOwner.UserId == null)
            {
                phoneOwner.UserId = userId.Value;
                phoneOwner.FullName = fullName;
                if (!string.IsNullOrWhiteSpace(email)) phoneOwner.Email = email;
                if (!string.IsNullOrWhiteSpace(address)) phoneOwner.Address = address;
                phoneOwner.UpdatedAt = now;
                customer = phoneOwner;
            }
            else
            {
                customer = new Customer
                {
                    UserId = userId.Value,
                    FullName = fullName,
                    Phone = phone,
                    Email = email,
                    Address = address,
                    CreatedAt = now,
                    UpdatedAt = now
                };
                _context.Customers.Add(customer);
            }
        }
        else
        {
            customer = await _context.Customers.FirstOrDefaultAsync(c => c.Phone == phone);
            if (customer != null)
            {
                if (string.IsNullOrWhiteSpace(customer.Email) && !string.IsNullOrWhiteSpace(email))
                    customer.Email = email;
                if (string.IsNullOrWhiteSpace(customer.Address) && !string.IsNullOrWhiteSpace(address))
                    customer.Address = address;
                customer.UpdatedAt = now;
            }
            else
            {
                customer = new Customer
                {
                    FullName = fullName,
                    Phone = phone,
                    Email = email,
                    Address = address,
                    CreatedAt = now,
                    UpdatedAt = now
                };
                _context.Customers.Add(customer);
            }
        }

        // Build BookingItems using authoritative DB prices
        var bookingItems = new List<BookingItem>();
        foreach (var (pkgId, qty) in packageQuantities)
        {
            var pkg = packages[pkgId];
            bookingItems.Add(new BookingItem
            {
                PackageId = pkg.PackageId,
                ServiceId = null,
                ItemName = pkg.Name,
                Quantity = qty,
                UnitPrice = pkg.Price,
                TotalPrice = pkg.Price * qty,
                CreatedAt = now
            });
        }

        foreach (var (svcId, qty) in serviceQuantities)
        {
            var svc = services[svcId];
            bookingItems.Add(new BookingItem
            {
                PackageId = null,
                ServiceId = svc.ServiceId,
                ItemName = svc.Name,
                Quantity = qty,
                UnitPrice = svc.Price,
                TotalPrice = svc.Price * qty,
                CreatedAt = now
            });
        }

        decimal subtotal = bookingItems.Sum(i => i.TotalPrice);
        decimal discountAmount = 0m;
        decimal totalAmount = subtotal - discountAmount;
        decimal depositAmount = Math.Round(totalAmount * DepositRate, 0, MidpointRounding.AwayFromZero);

        var bookingCode = await GenerateUniqueBookingCodeAsync();

        var booking = new Booking
        {
            Customer = customer,
            BookingCode = bookingCode,
            BookingDate = now,
            EventDate = request.EventDate,
            Status = "PENDING",
            Subtotal = subtotal,
            DiscountAmount = discountAmount,
            TotalAmount = totalAmount,
            DepositAmount = depositAmount,
            Note = note,
            CreatedAt = now,
            UpdatedAt = now,
            BookingItems = bookingItems
        };

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        var createdBooking = await LoadBookingDetailQuery()
            .FirstAsync(b => b.BookingId == booking.BookingId);

        return new BookingActionResponse
        {
            Success = true,
            Message = $"Đặt lịch thành công! Mã đơn của bạn là {bookingCode}.",
            Booking = MapToDetailDto(createdBooking)
        };
    }

    public async Task<BookingListResponse> GetMyBookingsAsync(Guid userId, string? status, int page = 1, int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize <= 0 || pageSize > 50) pageSize = 10;

        var customerIds = await _context.Customers
            .AsNoTracking()
            .Where(c => c.UserId == userId)
            .Select(c => c.CustomerId)
            .ToListAsync();

        if (customerIds.Count == 0)
        {
            return new BookingListResponse
            {
                Success = true,
                Message = "Chưa có lịch đặt nào.",
                Items = new(),
                TotalItems = 0,
                Page = page,
                PageSize = pageSize,
                TotalPages = 0
            };
        }

        var query = LoadBookingDetailQuery()
            .Where(b => customerIds.Contains(b.CustomerId));

        if (!string.IsNullOrWhiteSpace(status) && status.ToUpper() != "ALL")
        {
            var normalizedStatus = status.Trim().ToUpper();
            query = query.Where(b => b.Status == normalizedStatus);
        }

        var totalItems = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

        var list = await query
            .OrderByDescending(b => b.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new BookingListResponse
        {
            Success = true,
            Message = "Lấy danh sách đơn đặt lịch thành công.",
            Items = list.Select(MapToDetailDto).ToList(),
            TotalItems = totalItems,
            Page = page,
            PageSize = pageSize,
            TotalPages = totalPages
        };
    }

    public async Task<BookingActionResponse> GetBookingDetailAsync(Guid userId, string bookingCode)
    {
        if (string.IsNullOrWhiteSpace(bookingCode))
        {
            return new BookingActionResponse { Success = false, Message = "Mã đặt lịch không hợp lệ." };
        }

        var code = bookingCode.Trim().ToUpper();
        var booking = await LoadBookingDetailQuery()
            .FirstOrDefaultAsync(b => b.BookingCode.ToUpper() == code && b.Customer.UserId == userId);

        if (booking == null)
        {
            return new BookingActionResponse
            {
                Success = false,
                Message = "Không tìm thấy đơn đặt lịch hoặc bạn không có quyền xem đơn này."
            };
        }

        return new BookingActionResponse
        {
            Success = true,
            Message = "Thành công.",
            Booking = MapToDetailDto(booking)
        };
    }

    public async Task<BookingActionResponse> LookupBookingAsync(string bookingCode, string phone)
    {
        if (string.IsNullOrWhiteSpace(bookingCode) || string.IsNullOrWhiteSpace(phone))
        {
            return new BookingActionResponse
            {
                Success = false,
                Message = "Vui lòng nhập đầy đủ Mã đặt lịch và Số điện thoại."
            };
        }

        var code = bookingCode.Trim().ToUpper();
        var cleanPhone = phone.Trim();

        var booking = await LoadBookingDetailQuery()
            .FirstOrDefaultAsync(b => b.BookingCode.ToUpper() == code && b.Customer.Phone == cleanPhone);

        if (booking == null)
        {
            return new BookingActionResponse
            {
                Success = false,
                Message = "Không tìm thấy đơn đặt lịch khớp với Mã đơn và Số điện thoại đã nhập."
            };
        }

        return new BookingActionResponse
        {
            Success = true,
            Message = "Tra cứu đơn đặt lịch thành công.",
            Booking = MapToDetailDto(booking)
        };
    }

    public async Task<BookingActionResponse> CancelBookingAsync(Guid userId, long bookingId, string? reason)
    {
        var booking = await _context.Bookings
            .Include(b => b.Customer)
            .FirstOrDefaultAsync(b => b.BookingId == bookingId && b.Customer.UserId == userId);

        if (booking == null)
        {
            return new BookingActionResponse
            {
                Success = false,
                Message = "Không tìm thấy đơn đặt lịch cần hủy."
            };
        }

        if (booking.Status != "PENDING")
        {
            return new BookingActionResponse
            {
                Success = false,
                Message = "Chỉ có thể hủy đơn khi đang ở trạng thái Chờ xác nhận (PENDING). Vui lòng liên hệ Studio để được hỗ trợ."
            };
        }

        booking.Status = "CANCELLED";
        booking.UpdatedAt = DateTime.UtcNow;
        if (!string.IsNullOrWhiteSpace(reason))
        {
            var reasonNote = $"[Khách hủy]: {reason.Trim()}";
            booking.Note = string.IsNullOrWhiteSpace(booking.Note)
                ? reasonNote
                : $"{booking.Note}\n{reasonNote}";
        }

        await _context.SaveChangesAsync();

        var refreshed = await LoadBookingDetailQuery()
            .FirstAsync(b => b.BookingId == bookingId);

        return new BookingActionResponse
        {
            Success = true,
            Message = "Đã hủy đơn đặt lịch thành công.",
            Booking = MapToDetailDto(refreshed)
        };
    }

    private IQueryable<Booking> LoadBookingDetailQuery()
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

    private static BookingDetailDto MapToDetailDto(Booking booking)
    {
        var paidAmount = booking.Payments
            .Where(p => p.PaymentStatus == "PAID")
            .Sum(p => p.Amount);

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
            Items = booking.BookingItems
                .OrderBy(i => i.BookingItemId)
                .Select(i => new BookingItemDto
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
                })
                .ToList(),
            Payments = booking.Payments
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new BookingPaymentBriefDto
                {
                    PaymentId = p.PaymentId,
                    Amount = p.Amount,
                    PaymentMethod = p.PaymentMethod,
                    PaymentStatus = p.PaymentStatus,
                    TransactionCode = p.TransactionCode,
                    PaymentDate = p.PaymentDate,
                    Note = p.Note,
                    CreatedAt = p.CreatedAt
                })
                .ToList(),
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

    private async Task<string> GenerateUniqueBookingCodeAsync()
    {
        var datePart = DateTime.UtcNow.ToString("yyyyMMdd");
        for (int attempt = 0; attempt < 10; attempt++)
        {
            var suffix = Random.Shared.Next(1000, 9999);
            var code = $"HS-{datePart}-{suffix}";
            var exists = await _context.Bookings.AsNoTracking().AnyAsync(b => b.BookingCode == code);
            if (!exists)
            {
                return code;
            }
        }

        return $"HS-{datePart}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}";
    }
}
