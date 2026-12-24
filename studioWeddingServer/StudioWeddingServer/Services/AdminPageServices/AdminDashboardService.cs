using Microsoft.EntityFrameworkCore;
using StudioWeddingServer.DTOs.AdminPageDTOs;
using StudioWeddingServer.Models;

namespace StudioWeddingServer.Services.AdminPageServices;

public interface IAdminDashboardService
{
    Task<AdminDashboardResponse> GetOverviewAsync(int? year);
    Task<PagedAdminResponse<UpcomingBookingRowDto>> GetUpcomingEventsPagedAsync(int page = 1, int pageSize = 6);
    Task<PagedAdminResponse<UpcomingBookingRowDto>> GetRecentBookingsPagedAsync(int page = 1, int pageSize = 6);
}

public class AdminDashboardService : IAdminDashboardService
{
    private readonly StudioWeddingDbContext _context;

    public AdminDashboardService(StudioWeddingDbContext context)
    {
        _context = context;
    }

    public async Task<AdminDashboardResponse> GetOverviewAsync(int? year)
    {
        var now = DateTime.UtcNow;
        var selectedYear = year.HasValue && year.Value >= 2020 && year.Value <= 2100
            ? year.Value
            : now.Year;

        var bookings = await _context.Bookings
            .AsNoTracking()
            .Include(b => b.Customer)
            .Include(b => b.Payments)
            .Include(b => b.BookingItems)
            .ToListAsync();

        var payments = await _context.Payments
            .AsNoTracking()
            .ToListAsync();

        var paidPayments = payments.Where(p => p.PaymentStatus == "PAID").ToList();

        var availableYears = bookings.Select(b => b.BookingDate.Year)
            .Concat(paidPayments.Select(p => (p.PaymentDate ?? p.CreatedAt).Year))
            .Append(now.Year)
            .Distinct()
            .OrderByDescending(y => y)
            .ToList();

        decimal totalPaidRevenue = paidPayments.Sum(p => p.Amount);

        var curMonthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var prevMonthStart = curMonthStart.AddMonths(-1);

        decimal currentMonthRev = paidPayments
            .Where(p => (p.PaymentDate ?? p.CreatedAt) >= curMonthStart)
            .Sum(p => p.Amount);

        decimal prevMonthRev = paidPayments
            .Where(p =>
            {
                var dt = p.PaymentDate ?? p.CreatedAt;
                return dt >= prevMonthStart && dt < curMonthStart;
            })
            .Sum(p => p.Amount);

        double growthPercent = prevMonthRev > 0
            ? Math.Round((double)((currentMonthRev - prevMonthRev) / prevMonthRev) * 100, 1)
            : currentMonthRev > 0 ? 100.0 : 0.0;

        int totalCustomers = await _context.Customers.AsNoTracking().CountAsync();
        int newCustomersThisMonth = await _context.Customers
            .AsNoTracking()
            .CountAsync(c => c.CreatedAt >= curMonthStart);

        var reviews = await _context.Reviews.AsNoTracking().ToListAsync();
        double avgRating = reviews.Count > 0 ? Math.Round(reviews.Average(r => r.Rating), 1) : 0.0;
        int pendingReviews = reviews.Count(r => !r.IsApproved);

        int newContacts = await _context.ContactRequests
            .AsNoTracking()
            .CountAsync(c => c.Status == "NEW");

        // 1. Monthly Revenue & Bookings for selectedYear (12 months)
        var monthlyTrends = Enumerable.Range(1, 12).Select(m =>
        {
            var monthRev = paidPayments
                .Where(p =>
                {
                    var dt = p.PaymentDate ?? p.CreatedAt;
                    return dt.Year == selectedYear && dt.Month == m;
                })
                .Sum(p => p.Amount);

            var monthBookings = bookings.Count(b => b.BookingDate.Year == selectedYear && b.BookingDate.Month == m);

            return new MonthlyRevenuePointDto
            {
                Month = m,
                Label = $"Tháng {m}",
                Revenue = monthRev,
                BookingCount = monthBookings
            };
        }).ToList();

        // 2. Booking Status Distribution
        var statusLabels = new (string Key, string Label)[]
        {
            ("PENDING", "Chờ xác nhận"),
            ("CONFIRMED", "Đã xác nhận"),
            ("IN_PROGRESS", "Đang thực hiện"),
            ("COMPLETED", "Hoàn thành"),
            ("CANCELLED", "Đã hủy")
        };

        var statusDist = statusLabels.Select(s => new NamedCountPointDto
        {
            Key = s.Key,
            Label = s.Label,
            Count = bookings.Count(b => b.Status == s.Key),
            Amount = bookings.Where(b => b.Status == s.Key).Sum(b => b.TotalAmount)
        }).ToList();

        // 3. Top Booked Packages & Services (non-cancelled)
        var topItems = bookings
            .Where(b => b.Status != "CANCELLED")
            .SelectMany(b => b.BookingItems)
            .GroupBy(i => new { Type = i.PackageId.HasValue ? "PACKAGE" : "SERVICE", i.ItemName })
            .Select(g => new TopItemMetricDto
            {
                ItemType = g.Key.Type,
                ItemName = g.Key.ItemName,
                QuantitySold = g.Sum(x => x.Quantity),
                TotalRevenue = g.Sum(x => x.TotalPrice)
            })
            .OrderByDescending(x => x.TotalRevenue)
            .Take(8)
            .ToList();

        // 4. Payment Method Breakdown (PAID)
        var methodLabels = new Dictionary<string, string>
        {
            ["BANK_TRANSFER"] = "Chuyển khoản",
            ["VNPAY"] = "VNPay",
            ["MOMO"] = "Ví MoMo",
            ["CASH"] = "Tiền mặt",
            ["CARD"] = "Thẻ",
            ["OTHER"] = "Khác"
        };

        var paymentMethodBreakdown = paidPayments
            .GroupBy(p => p.PaymentMethod)
            .Select(g => new NamedCountPointDto
            {
                Key = g.Key,
                Label = methodLabels.GetValueOrDefault(g.Key, g.Key),
                Count = g.Count(),
                Amount = g.Sum(x => x.Amount)
            })
            .OrderByDescending(x => x.Amount)
            .ToList();

        // 5. Upcoming events (next 14 days) & recent bookings
        var today = DateOnly.FromDateTime(now);
        var next14 = today.AddDays(14);

        var upcomingEvents = bookings
            .Where(b => b.EventDate != null && b.EventDate >= today && b.EventDate <= next14 && b.Status != "CANCELLED")
            .OrderBy(b => b.EventDate)
            .Take(8)
            .Select(MapRow)
            .ToList();

        var recentBookings = bookings
            .OrderByDescending(b => b.CreatedAt)
            .Take(6)
            .Select(MapRow)
            .ToList();

        return new AdminDashboardResponse
        {
            Success = true,
            Message = "Tải dữ liệu phân tích thành công.",
            Data = new AdminDashboardOverviewDto
            {
                SelectedYear = selectedYear,
                AvailableYears = availableYears,
                TotalPaidRevenue = totalPaidRevenue,
                CurrentMonthRevenue = currentMonthRev,
                PreviousMonthRevenue = prevMonthRev,
                RevenueGrowthPercent = growthPercent,
                TotalBookings = bookings.Count,
                PendingBookings = bookings.Count(b => b.Status == "PENDING"),
                ConfirmedBookings = bookings.Count(b => b.Status == "CONFIRMED"),
                CompletedBookings = bookings.Count(b => b.Status == "COMPLETED"),
                TotalCustomers = totalCustomers,
                NewCustomersThisMonth = newCustomersThisMonth,
                AverageRating = avgRating,
                PendingReviews = pendingReviews,
                NewContacts = newContacts,
                MonthlyTrends = monthlyTrends,
                BookingStatusDistribution = statusDist,
                TopItems = topItems,
                PaymentMethodBreakdown = paymentMethodBreakdown,
                UpcomingEvents = upcomingEvents,
                RecentBookings = recentBookings
            }
        };
    }

    public async Task<PagedAdminResponse<UpcomingBookingRowDto>> GetUpcomingEventsPagedAsync(int page = 1, int pageSize = 6)
    {
        if (page < 1) page = 1;
        if (pageSize <= 0 || pageSize > 50) pageSize = 6;

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var next30 = today.AddDays(30);

        var query = _context.Bookings
            .AsNoTracking()
            .Include(b => b.Customer)
            .Include(b => b.Payments)
            .Where(b => b.EventDate != null && b.EventDate >= today && b.EventDate <= next30 && b.Status != "CANCELLED");

        var totalItems = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

        var rows = await query
            .OrderBy(b => b.EventDate)
            .ThenBy(b => b.BookingId)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedAdminResponse<UpcomingBookingRowDto>
        {
            Success = true,
            Message = "Thành công.",
            Items = rows.Select(MapRow).ToList(),
            TotalItems = totalItems,
            Page = page,
            PageSize = pageSize,
            TotalPages = totalPages
        };
    }

    public async Task<PagedAdminResponse<UpcomingBookingRowDto>> GetRecentBookingsPagedAsync(int page = 1, int pageSize = 6)
    {
        if (page < 1) page = 1;
        if (pageSize <= 0 || pageSize > 50) pageSize = 6;

        var query = _context.Bookings
            .AsNoTracking()
            .Include(b => b.Customer)
            .Include(b => b.Payments);

        var totalItems = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

        var rows = await query
            .OrderByDescending(b => b.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedAdminResponse<UpcomingBookingRowDto>
        {
            Success = true,
            Message = "Thành công.",
            Items = rows.Select(MapRow).ToList(),
            TotalItems = totalItems,
            Page = page,
            PageSize = pageSize,
            TotalPages = totalPages
        };
    }

    private static UpcomingBookingRowDto MapRow(Booking b) => new()
    {
        BookingId = b.BookingId,
        BookingCode = b.BookingCode,
        CustomerName = b.Customer.FullName,
        CustomerPhone = b.Customer.Phone,
        EventDate = b.EventDate,
        Status = b.Status,
        TotalAmount = b.TotalAmount,
        PaidAmount = b.Payments.Where(p => p.PaymentStatus == "PAID").Sum(p => p.Amount),
        CreatedAt = b.CreatedAt
    };
}
