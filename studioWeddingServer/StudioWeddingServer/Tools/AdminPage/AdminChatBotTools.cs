using System.Globalization;
using System.Text.Json;
using Google.GenAI.Types;
using Microsoft.EntityFrameworkCore;
using StudioWeddingServer.DTOs.AdminPageDTOs;
using StudioWeddingServer.Models;

namespace StudioWeddingServer.Tools.AdminPage;

public record AdminChatBotCallerContext(
    Guid UserId,
    string DisplayName,
    HashSet<string> Roles,
    HashSet<string> Permissions
)
{
    public bool IsAdmin => Roles.Contains("ADMIN");

    public bool HasPermission(string permissionName) =>
        IsAdmin || Permissions.Contains(permissionName.ToUpperInvariant());
}

public record AdminChatBotToolResult(
    Dictionary<string, object> Payload,
    List<AdminChatBotSuggestedLink> SuggestedLinks,
    bool MutatedData = false
);

/// <summary>
/// 9 Tool nghiệp vụ quản trị (5 Read-only + 4 Action Tools có kiểm tra quyền RBAC theo tài khoản đang đăng nhập).
/// </summary>
public class AdminChatBotTools
{
    private static readonly HashSet<string> ValidBookingStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "PENDING", "CONFIRMED", "IN_PROGRESS", "COMPLETED", "CANCELLED"
    };

    private static readonly HashSet<string> ValidContactStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "NEW", "CONTACTED", "DONE"
    };

    private readonly StudioWeddingDbContext _context;

    public AdminChatBotTools(StudioWeddingDbContext context)
    {
        _context = context;
    }

    public List<Tool> GetToolDeclarations()
    {
        return new List<Tool>
        {
            new Tool
            {
                FunctionDeclarations = new List<FunctionDeclaration>
                {
                    // ===== NHÓM A: BÁO CÁO & TRA CỨU NHANH (READ-ONLY) =====
                    new FunctionDeclaration
                    {
                        Name = "get_studio_kpi_summary",
                        Description = "Thống kê doanh thu thực thu (PAID) theo năm và tháng, tổng số đơn, đơn hoàn thành, tỷ lệ hủy và top gói cưới / dịch vụ bán chạy nhất.",
                        Parameters = new Schema
                        {
                            Type = Google.GenAI.Types.Type.Object,
                            Properties = new Dictionary<string, Schema>
                            {
                                ["year"] = new Schema
                                {
                                    Type = Google.GenAI.Types.Type.Integer,
                                    Description = "Năm cần thống kê (mặc định năm hiện tại, ví dụ 2026)."
                                },
                                ["month"] = new Schema
                                {
                                    Type = Google.GenAI.Types.Type.Integer,
                                    Description = "Tháng cụ thể từ 1 đến 12 (mặc định tháng hiện tại)."
                                }
                            }
                        }
                    },
                    new FunctionDeclaration
                    {
                        Name = "get_pending_work_queue",
                        Description = "Tổng hợp toàn bộ công việc tồn đọng cần xử lý ngay: đơn đặt lịch PENDING, giao dịch cọc chờ xác nhận, yêu cầu tư vấn NEW và đánh giá chờ duyệt.",
                        Parameters = new Schema
                        {
                            Type = Google.GenAI.Types.Type.Object,
                            Properties = new Dictionary<string, Schema>()
                        }
                    },
                    new FunctionDeclaration
                    {
                        Name = "search_admin_bookings",
                        Description = "Tìm kiếm và lọc danh sách đơn đặt lịch theo trạng thái, mã đơn, tên khách, số điện thoại hoặc khoảng ngày sự kiện.",
                        Parameters = new Schema
                        {
                            Type = Google.GenAI.Types.Type.Object,
                            Properties = new Dictionary<string, Schema>
                            {
                                ["status"] = new Schema
                                {
                                    Type = Google.GenAI.Types.Type.String,
                                    Description = "Trạng thái đơn: PENDING, CONFIRMED, IN_PROGRESS, COMPLETED, CANCELLED hoặc ALL."
                                },
                                ["keyword"] = new Schema
                                {
                                    Type = Google.GenAI.Types.Type.String,
                                    Description = "Mã đơn (BK...), tên khách hàng hoặc số điện thoại."
                                },
                                ["eventFrom"] = new Schema
                                {
                                    Type = Google.GenAI.Types.Type.String,
                                    Description = "Lọc ngày sự kiện từ ngày (YYYY-MM-DD)."
                                },
                                ["eventTo"] = new Schema
                                {
                                    Type = Google.GenAI.Types.Type.String,
                                    Description = "Lọc ngày sự kiện đến ngày (YYYY-MM-DD)."
                                },
                                ["limit"] = new Schema
                                {
                                    Type = Google.GenAI.Types.Type.Integer,
                                    Description = "Số lượng đơn tối đa trả về (mặc định 10, tối đa 20)."
                                }
                            }
                        }
                    },
                    new FunctionDeclaration
                    {
                        Name = "get_upcoming_schedule",
                        Description = "Lấy lịch chụp ảnh cưới / sự kiện sắp diễn ra trong N ngày tới (không tính đơn đã hủy) để điều phối ekip.",
                        Parameters = new Schema
                        {
                            Type = Google.GenAI.Types.Type.Object,
                            Properties = new Dictionary<string, Schema>
                            {
                                ["daysAhead"] = new Schema
                                {
                                    Type = Google.GenAI.Types.Type.Integer,
                                    Description = "Số ngày tới cần xem lịch (mặc định 7, tối đa 60)."
                                }
                            }
                        }
                    },
                    new FunctionDeclaration
                    {
                        Name = "search_customers_and_contacts",
                        Description = "Tra cứu danh bạ khách hàng (kèm số đơn & tổng chi tiêu) hoặc danh sách yêu cầu tư vấn từ trang User/Chatbot.",
                        Parameters = new Schema
                        {
                            Type = Google.GenAI.Types.Type.Object,
                            Properties = new Dictionary<string, Schema>
                            {
                                ["mode"] = new Schema
                                {
                                    Type = Google.GenAI.Types.Type.String,
                                    Description = "Chọn 'customers' (danh bạ khách), 'contacts' (yêu cầu tư vấn), hoặc 'both' (cả hai)."
                                },
                                ["keyword"] = new Schema
                                {
                                    Type = Google.GenAI.Types.Type.String,
                                    Description = "Tên, SĐT hoặc email cần tìm."
                                },
                                ["contactStatus"] = new Schema
                                {
                                    Type = Google.GenAI.Types.Type.String,
                                    Description = "Trạng thái yêu cầu tư vấn: NEW, CONTACTED, DONE hoặc ALL."
                                }
                            }
                        }
                    },

                    // ===== NHÓM B: THAO TÁC VẬN HÀNH TRỰC TIẾP (ACTION TOOLS + RBAC) =====
                    new FunctionDeclaration
                    {
                        Name = "update_booking_status",
                        Description = "Cập nhật trạng thái đơn đặt lịch sang CONFIRMED, IN_PROGRESS, COMPLETED hoặc CANCELLED theo mã đơn hoặc BookingId. Yêu cầu quyền BOOKING_UPDATE.",
                        Parameters = new Schema
                        {
                            Type = Google.GenAI.Types.Type.Object,
                            Properties = new Dictionary<string, Schema>
                            {
                                ["bookingCode"] = new Schema
                                {
                                    Type = Google.GenAI.Types.Type.String,
                                    Description = "Mã đơn đặt lịch (ví dụ: BK20261201001)."
                                },
                                ["bookingId"] = new Schema
                                {
                                    Type = Google.GenAI.Types.Type.Integer,
                                    Description = "ID số của đơn đặt lịch (dùng khi không có mã đơn)."
                                },
                                ["newStatus"] = new Schema
                                {
                                    Type = Google.GenAI.Types.Type.String,
                                    Description = "Trạng thái mới: PENDING, CONFIRMED, IN_PROGRESS, COMPLETED hoặc CANCELLED."
                                },
                                ["note"] = new Schema
                                {
                                    Type = Google.GenAI.Types.Type.String,
                                    Description = "Ghi chú thêm khi đổi trạng thái (không bắt buộc)."
                                }
                            },
                            Required = new List<string> { "newStatus" }
                        }
                    },
                    new FunctionDeclaration
                    {
                        Name = "confirm_payment_deposit",
                        Description = "Xác nhận đã nhận tiền cọc / thanh toán (chuyển giao dịch sang PAID) theo mã đơn đặt lịch, PaymentId hoặc mã giao dịch. Yêu cầu quyền BOOKING_UPDATE.",
                        Parameters = new Schema
                        {
                            Type = Google.GenAI.Types.Type.Object,
                            Properties = new Dictionary<string, Schema>
                            {
                                ["bookingCode"] = new Schema
                                {
                                    Type = Google.GenAI.Types.Type.String,
                                    Description = "Mã đơn đặt lịch có giao dịch đang chờ xác nhận (ví dụ: BK20261201001)."
                                },
                                ["paymentId"] = new Schema
                                {
                                    Type = Google.GenAI.Types.Type.Integer,
                                    Description = "ID của giao dịch thanh toán (nếu biết chính xác)."
                                },
                                ["transactionCode"] = new Schema
                                {
                                    Type = Google.GenAI.Types.Type.String,
                                    Description = "Mã giao dịch ngân hàng / tham chiếu (nếu có)."
                                },
                                ["note"] = new Schema
                                {
                                    Type = Google.GenAI.Types.Type.String,
                                    Description = "Ghi chú xác nhận thanh toán."
                                }
                            }
                        }
                    },
                    new FunctionDeclaration
                    {
                        Name = "update_contact_request_status",
                        Description = "Cập nhật trạng thái yêu cầu tư vấn sang CONTACTED (đã liên hệ) hoặc DONE (hoàn tất) và tự động ghi nhận người xử lý.",
                        Parameters = new Schema
                        {
                            Type = Google.GenAI.Types.Type.Object,
                            Properties = new Dictionary<string, Schema>
                            {
                                ["contactRequestId"] = new Schema
                                {
                                    Type = Google.GenAI.Types.Type.Integer,
                                    Description = "ID của yêu cầu tư vấn (ví dụ: 5)."
                                },
                                ["newStatus"] = new Schema
                                {
                                    Type = Google.GenAI.Types.Type.String,
                                    Description = "Trạng thái mới: NEW, CONTACTED hoặc DONE."
                                }
                            },
                            Required = new List<string> { "contactRequestId", "newStatus" }
                        }
                    },
                    new FunctionDeclaration
                    {
                        Name = "moderate_customer_review",
                        Description = "Duyệt hiển thị (isApproved = true) hoặc ẩn (isApproved = false) đánh giá của khách hàng. Yêu cầu quyền REVIEW_APPROVE.",
                        Parameters = new Schema
                        {
                            Type = Google.GenAI.Types.Type.Object,
                            Properties = new Dictionary<string, Schema>
                            {
                                ["reviewId"] = new Schema
                                {
                                    Type = Google.GenAI.Types.Type.Integer,
                                    Description = "ID của đánh giá cần duyệt hoặc ẩn."
                                },
                                ["isApproved"] = new Schema
                                {
                                    Type = Google.GenAI.Types.Type.Boolean,
                                    Description = "true để duyệt hiển thị lên website, false để ẩn đánh giá."
                                }
                            },
                            Required = new List<string> { "reviewId", "isApproved" }
                        }
                    }
                }
            }
        };
    }

    public async Task<AdminChatBotToolResult> ExecuteAsync(
        string toolName,
        IDictionary<string, object>? args,
        AdminChatBotCallerContext caller)
    {
        return toolName switch
        {
            "get_studio_kpi_summary" => await GetStudioKpiSummaryAsync(args),
            "get_pending_work_queue" => await GetPendingWorkQueueAsync(),
            "search_admin_bookings" => await SearchAdminBookingsAsync(args, caller),
            "get_upcoming_schedule" => await GetUpcomingScheduleAsync(args),
            "search_customers_and_contacts" => await SearchCustomersAndContactsAsync(args),
            "update_booking_status" => await UpdateBookingStatusAsync(args, caller),
            "confirm_payment_deposit" => await ConfirmPaymentDepositAsync(args, caller),
            "update_contact_request_status" => await UpdateContactRequestStatusAsync(args, caller),
            "moderate_customer_review" => await ModerateCustomerReviewAsync(args, caller),
            _ => new AdminChatBotToolResult(
                new Dictionary<string, object> { ["error"] = $"Tool quản trị '{toolName}' không tồn tại." },
                new List<AdminChatBotSuggestedLink>())
        };
    }

    // ==================== 1. THỐNG KÊ KPI DOANH THU & HIỆU SUẤT ====================
    private async Task<AdminChatBotToolResult> GetStudioKpiSummaryAsync(IDictionary<string, object>? args)
    {
        var now = DateTime.Now;
        var year = GetInt(args, "year") ?? now.Year;
        var month = GetInt(args, "month") ?? now.Month;
        if (month < 1 || month > 12) month = now.Month;

        var paidPayments = await _context.Payments
            .AsNoTracking()
            .Where(p => p.PaymentStatus == "PAID")
            .Select(p => new
            {
                p.Amount,
                Date = p.PaymentDate ?? p.CreatedAt
            })
            .ToListAsync();

        var totalPaidAllTime = paidPayments.Sum(p => p.Amount);
        var revenueYear = paidPayments.Where(p => p.Date.Year == year).Sum(p => p.Amount);
        var revenueMonth = paidPayments.Where(p => p.Date.Year == year && p.Date.Month == month).Sum(p => p.Amount);

        var bookings = await _context.Bookings
            .AsNoTracking()
            .Select(b => new
            {
                b.Status,
                b.TotalAmount,
                b.CreatedAt
            })
            .ToListAsync();

        var totalBookings = bookings.Count;
        var yearBookings = bookings.Where(b => b.CreatedAt.Year == year).ToList();
        var completedCount = bookings.Count(b => b.Status == "COMPLETED");
        var cancelledCount = bookings.Count(b => b.Status == "CANCELLED");
        var pendingCount = bookings.Count(b => b.Status == "PENDING");
        var confirmedCount = bookings.Count(b => b.Status == "CONFIRMED");
        var cancelRate = totalBookings > 0
            ? Math.Round(cancelledCount * 100.0 / totalBookings, 1)
            : 0;

        var topItems = await _context.BookingItems
            .AsNoTracking()
            .Where(i => i.Booking.Status != "CANCELLED")
            .GroupBy(i => i.ItemName)
            .Select(g => new
            {
                ItemName = g.Key,
                OrderCount = g.Count(),
                TotalValue = g.Sum(x => x.TotalPrice)
            })
            .OrderByDescending(x => x.TotalValue)
            .Take(5)
            .ToListAsync();

        var totalCustomers = await _context.Customers.AsNoTracking().CountAsync();
        var approvedReviews = await _context.Reviews
            .AsNoTracking()
            .Where(r => r.IsApproved)
            .Select(r => (double)r.Rating)
            .ToListAsync();

        var avgRating = approvedReviews.Count > 0 ? Math.Round(approvedReviews.Average(), 2) : 0;

        return new AdminChatBotToolResult(
            new Dictionary<string, object>
            {
                ["year"] = year,
                ["month"] = month,
                ["revenueAllTimeVnd"] = totalPaidAllTime,
                ["revenueInYearVnd"] = revenueYear,
                ["revenueInMonthVnd"] = revenueMonth,
                ["totalBookingsAllTime"] = totalBookings,
                ["bookingsCreatedInYear"] = yearBookings.Count,
                ["pendingBookings"] = pendingCount,
                ["confirmedBookings"] = confirmedCount,
                ["completedBookings"] = completedCount,
                ["cancelledBookings"] = cancelledCount,
                ["cancelRatePercent"] = cancelRate,
                ["totalCustomers"] = totalCustomers,
                ["averageApprovedRating"] = avgRating,
                ["approvedReviewsCount"] = approvedReviews.Count,
                ["topSellingItems"] = topItems
            },
            new List<AdminChatBotSuggestedLink>
            {
                new() { Label = "Mở Dashboard Phân tích", Path = "/quan-tri-hy-su-studio/tong-quan" },
                new() { Label = "Xem Đơn đặt lịch", Path = "/quan-tri-hy-su-studio/don-dat-lich" }
            });
    }

    // ==================== 2. TỔNG HỢP VIỆC TỒN ĐỌNG CẦN DUYỆT ====================
    private async Task<AdminChatBotToolResult> GetPendingWorkQueueAsync()
    {
        var pendingBookings = await _context.Bookings
            .AsNoTracking()
            .Include(b => b.Customer)
            .Where(b => b.Status == "PENDING")
            .OrderBy(b => b.EventDate ?? DateOnly.MaxValue)
            .ThenByDescending(b => b.CreatedAt)
            .Take(6)
            .Select(b => new
            {
                b.BookingId,
                b.BookingCode,
                CustomerName = b.Customer.FullName,
                CustomerPhone = b.Customer.Phone,
                EventDate = b.EventDate != null ? b.EventDate.Value.ToString("yyyy-MM-dd") : "Chưa chốt",
                b.TotalAmount,
                b.DepositAmount
            })
            .ToListAsync();

        var totalPendingBookings = await _context.Bookings.AsNoTracking().CountAsync(b => b.Status == "PENDING");

        var pendingPayments = await _context.Payments
            .AsNoTracking()
            .Include(p => p.Booking)
                .ThenInclude(b => b.Customer)
            .Where(p => p.PaymentStatus == "PENDING")
            .OrderByDescending(p => p.CreatedAt)
            .Take(6)
            .Select(p => new
            {
                p.PaymentId,
                BookingCode = p.Booking.BookingCode,
                CustomerName = p.Booking.Customer.FullName,
                p.Amount,
                p.PaymentMethod,
                p.TransactionCode
            })
            .ToListAsync();

        var totalPendingPayments = await _context.Payments.AsNoTracking().CountAsync(p => p.PaymentStatus == "PENDING");

        var newContacts = await _context.ContactRequests
            .AsNoTracking()
            .Where(c => c.Status == "NEW")
            .OrderByDescending(c => c.CreatedAt)
            .Take(6)
            .Select(c => new
            {
                c.ContactRequestId,
                c.Name,
                c.Phone,
                c.Subject,
                c.Message,
                CreatedAt = c.CreatedAt.ToString("dd/MM/yyyy HH:mm")
            })
            .ToListAsync();

        var totalNewContacts = await _context.ContactRequests.AsNoTracking().CountAsync(c => c.Status == "NEW");

        var pendingReviews = await _context.Reviews
            .AsNoTracking()
            .Include(r => r.Customer)
            .Include(r => r.Booking)
            .Where(r => !r.IsApproved)
            .OrderByDescending(r => r.CreatedAt)
            .Take(6)
            .Select(r => new
            {
                r.ReviewId,
                BookingCode = r.Booking.BookingCode,
                CustomerName = r.Customer.FullName,
                r.Rating,
                r.Title,
                r.Comment
            })
            .ToListAsync();

        var totalPendingReviews = await _context.Reviews.AsNoTracking().CountAsync(r => !r.IsApproved);

        var links = new List<AdminChatBotSuggestedLink>();
        if (totalPendingBookings > 0) links.Add(new() { Label = $"Đơn chờ duyệt ({totalPendingBookings})", Path = "/quan-tri-hy-su-studio/don-dat-lich" });
        if (totalPendingPayments > 0) links.Add(new() { Label = $"Cọc chờ xác nhận ({totalPendingPayments})", Path = "/quan-tri-hy-su-studio/thanh-toan" });
        if (totalNewContacts > 0) links.Add(new() { Label = $"Tư vấn mới ({totalNewContacts})", Path = "/quan-tri-hy-su-studio/tu-van" });
        if (totalPendingReviews > 0) links.Add(new() { Label = $"Đánh giá chờ duyệt ({totalPendingReviews})", Path = "/quan-tri-hy-su-studio/danh-gia" });
        if (links.Count == 0) links.Add(new() { Label = "Tổng quan Dashboard", Path = "/quan-tri-hy-su-studio/tong-quan" });

        return new AdminChatBotToolResult(
            new Dictionary<string, object>
            {
                ["summaryCounts"] = new
                {
                    pendingBookings = totalPendingBookings,
                    pendingPayments = totalPendingPayments,
                    newContacts = totalNewContacts,
                    pendingReviews = totalPendingReviews
                },
                ["pendingBookings"] = pendingBookings,
                ["pendingPayments"] = pendingPayments,
                ["newContacts"] = newContacts,
                ["pendingReviews"] = pendingReviews
            },
            links);
    }

    // ==================== 3. TÌM & LỌC ĐƠN ĐẶT LỊCH ====================
    private async Task<AdminChatBotToolResult> SearchAdminBookingsAsync(
        IDictionary<string, object>? args,
        AdminChatBotCallerContext caller)
    {
        if (!caller.HasPermission("BOOKING_VIEW"))
        {
            return PermissionDeniedResult("BOOKING_VIEW", "xem danh sách đơn đặt lịch");
        }

        var status = GetString(args, "status")?.Trim().ToUpperInvariant();
        var keyword = GetString(args, "keyword")?.Trim().ToLowerInvariant();
        var eventFrom = TryParseDateOnly(GetString(args, "eventFrom"));
        var eventTo = TryParseDateOnly(GetString(args, "eventTo"));
        var limit = Math.Clamp(GetInt(args, "limit") ?? 10, 1, 20);

        var query = _context.Bookings
            .AsNoTracking()
            .Include(b => b.Customer)
            .Include(b => b.BookingItems)
            .Include(b => b.Payments)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) && status != "ALL")
        {
            query = query.Where(b => b.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(b =>
                b.BookingCode.ToLower().Contains(keyword) ||
                b.Customer.FullName.ToLower().Contains(keyword) ||
                b.Customer.Phone.ToLower().Contains(keyword));
        }

        if (eventFrom.HasValue) query = query.Where(b => b.EventDate >= eventFrom.Value);
        if (eventTo.HasValue) query = query.Where(b => b.EventDate <= eventTo.Value);

        var totalMatched = await query.CountAsync();
        var rows = await query
            .OrderByDescending(b => b.CreatedAt)
            .Take(limit)
            .Select(b => new
            {
                b.BookingId,
                b.BookingCode,
                b.Status,
                CustomerName = b.Customer.FullName,
                CustomerPhone = b.Customer.Phone,
                EventDate = b.EventDate != null ? b.EventDate.Value.ToString("yyyy-MM-dd") : "Chưa chốt",
                b.TotalAmount,
                b.DepositAmount,
                PaidAmount = b.Payments.Where(p => p.PaymentStatus == "PAID").Sum(p => p.Amount),
                Items = b.BookingItems.Select(i => i.ItemName).ToList(),
                b.Note
            })
            .ToListAsync();

        return new AdminChatBotToolResult(
            new Dictionary<string, object>
            {
                ["totalMatched"] = totalMatched,
                ["returnedCount"] = rows.Count,
                ["bookings"] = rows
            },
            new List<AdminChatBotSuggestedLink>
            {
                new() { Label = "Quản lý Đơn đặt lịch", Path = "/quan-tri-hy-su-studio/don-dat-lich" }
            });
    }

    // ==================== 4. LỊCH CHỤP / SỰ KIỆN SẮP TỚI ====================
    private async Task<AdminChatBotToolResult> GetUpcomingScheduleAsync(IDictionary<string, object>? args)
    {
        var daysAhead = Math.Clamp(GetInt(args, "daysAhead") ?? 7, 1, 60);
        var today = DateOnly.FromDateTime(DateTime.Now);
        var endDate = today.AddDays(daysAhead);

        var events = await _context.Bookings
            .AsNoTracking()
            .Include(b => b.Customer)
            .Include(b => b.BookingItems)
            .Where(b => b.EventDate != null &&
                        b.EventDate >= today &&
                        b.EventDate <= endDate &&
                        b.Status != "CANCELLED")
            .OrderBy(b => b.EventDate)
            .ThenBy(b => b.BookingCode)
            .Take(25)
            .Select(b => new
            {
                b.BookingId,
                b.BookingCode,
                EventDate = b.EventDate!.Value.ToString("yyyy-MM-dd"),
                b.Status,
                CustomerName = b.Customer.FullName,
                CustomerPhone = b.Customer.Phone,
                Items = b.BookingItems.Select(i => i.ItemName).ToList(),
                b.TotalAmount,
                b.Note
            })
            .ToListAsync();

        return new AdminChatBotToolResult(
            new Dictionary<string, object>
            {
                ["fromDate"] = today.ToString("yyyy-MM-dd"),
                ["toDate"] = endDate.ToString("yyyy-MM-dd"),
                ["daysAhead"] = daysAhead,
                ["eventCount"] = events.Count,
                ["events"] = events
            },
            new List<AdminChatBotSuggestedLink>
            {
                new() { Label = "Mở lịch & Đơn đặt lịch", Path = "/quan-tri-hy-su-studio/don-dat-lich" },
                new() { Label = "Tổng quan Dashboard", Path = "/quan-tri-hy-su-studio/tong-quan" }
            });
    }

    // ==================== 5. TRA CỨU KHÁCH HÀNG & YÊU CẦU TƯ VẤN ====================
    private async Task<AdminChatBotToolResult> SearchCustomersAndContactsAsync(IDictionary<string, object>? args)
    {
        var mode = (GetString(args, "mode") ?? "both").Trim().ToLowerInvariant();
        var keyword = GetString(args, "keyword")?.Trim().ToLowerInvariant();
        var contactStatus = GetString(args, "contactStatus")?.Trim().ToUpperInvariant();

        var payload = new Dictionary<string, object>();
        var links = new List<AdminChatBotSuggestedLink>();

        if (mode is "customers" or "both")
        {
            var customerQuery = _context.Customers
                .AsNoTracking()
                .Include(c => c.Bookings)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                customerQuery = customerQuery.Where(c =>
                    c.FullName.ToLower().Contains(keyword) ||
                    c.Phone.ToLower().Contains(keyword) ||
                    (c.Email != null && c.Email.ToLower().Contains(keyword)));
            }

            var customers = await customerQuery
                .OrderByDescending(c => c.CreatedAt)
                .Take(10)
                .Select(c => new
                {
                    c.CustomerId,
                    c.FullName,
                    c.Phone,
                    c.Email,
                    BookingCount = c.Bookings.Count,
                    TotalSpentVnd = c.Bookings
                        .Where(b => b.Status != "CANCELLED")
                        .Sum(b => b.TotalAmount)
                })
                .ToListAsync();

            payload["customers"] = customers;
            links.Add(new() { Label = "Danh bạ Khách hàng", Path = "/quan-tri-hy-su-studio/khach-hang" });
        }

        if (mode is "contacts" or "both")
        {
            var contactQuery = _context.ContactRequests
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(contactStatus) && contactStatus != "ALL")
            {
                contactQuery = contactQuery.Where(c => c.Status == contactStatus);
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                contactQuery = contactQuery.Where(c =>
                    c.Name.ToLower().Contains(keyword) ||
                    (c.Phone != null && c.Phone.ToLower().Contains(keyword)) ||
                    (c.Email != null && c.Email.ToLower().Contains(keyword)) ||
                    c.Message.ToLower().Contains(keyword));
            }

            var contacts = await contactQuery
                .OrderByDescending(c => c.CreatedAt)
                .Take(10)
                .Select(c => new
                {
                    c.ContactRequestId,
                    c.Name,
                    c.Phone,
                    c.Email,
                    c.Subject,
                    c.Message,
                    c.Status,
                    CreatedAt = c.CreatedAt.ToString("dd/MM/yyyy HH:mm")
                })
                .ToListAsync();

            payload["contactRequests"] = contacts;
            links.Add(new() { Label = "Yêu cầu Tư vấn", Path = "/quan-tri-hy-su-studio/tu-van" });
        }

        return new AdminChatBotToolResult(payload, links);
    }

    // ==================== 6. CẬP NHẬT TRẠNG THÁI ĐƠN ĐẶT LỊCH ====================
    private async Task<AdminChatBotToolResult> UpdateBookingStatusAsync(
        IDictionary<string, object>? args,
        AdminChatBotCallerContext caller)
    {
        if (!caller.HasPermission("BOOKING_UPDATE"))
        {
            return PermissionDeniedResult("BOOKING_UPDATE", "cập nhật trạng thái đơn đặt lịch");
        }

        var bookingCode = GetString(args, "bookingCode")?.Trim().ToUpperInvariant();
        var bookingId = GetLong(args, "bookingId");
        var newStatus = GetString(args, "newStatus")?.Trim().ToUpperInvariant() ?? string.Empty;
        var note = GetString(args, "note")?.Trim();

        if (!ValidBookingStatuses.Contains(newStatus))
        {
            return new AdminChatBotToolResult(
                new Dictionary<string, object>
                {
                    ["success"] = false,
                    ["message"] = "Trạng thái không hợp lệ. Chỉ chấp nhận: PENDING, CONFIRMED, IN_PROGRESS, COMPLETED, CANCELLED."
                },
                new List<AdminChatBotSuggestedLink>());
        }

        if (string.IsNullOrWhiteSpace(bookingCode) && !bookingId.HasValue)
        {
            return new AdminChatBotToolResult(
                new Dictionary<string, object>
                {
                    ["success"] = false,
                    ["message"] = "Cần cung cấp chính xác mã đơn đặt lịch (ví dụ BK...) hoặc BookingId."
                },
                new List<AdminChatBotSuggestedLink>());
        }

        var query = _context.Bookings.Include(b => b.Customer).AsQueryable();
        var booking = !string.IsNullOrWhiteSpace(bookingCode)
            ? await query.FirstOrDefaultAsync(b => b.BookingCode.ToUpper() == bookingCode)
            : await query.FirstOrDefaultAsync(b => b.BookingId == bookingId!.Value);

        if (booking == null)
        {
            return new AdminChatBotToolResult(
                new Dictionary<string, object>
                {
                    ["success"] = false,
                    ["message"] = "Không tìm thấy đơn đặt lịch tương ứng trong hệ thống."
                },
                new List<AdminChatBotSuggestedLink>
                {
                    new() { Label = "Mở Đơn đặt lịch", Path = "/quan-tri-hy-su-studio/don-dat-lich" }
                });
        }

        var oldStatus = booking.Status;
        booking.Status = newStatus;
        if (!string.IsNullOrWhiteSpace(note))
        {
            booking.Note = string.IsNullOrWhiteSpace(booking.Note)
                ? $"[{caller.DisplayName}]: {note}"
                : $"{booking.Note}\n[{caller.DisplayName}]: {note}";
        }
        booking.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return new AdminChatBotToolResult(
            new Dictionary<string, object>
            {
                ["success"] = true,
                ["bookingId"] = booking.BookingId,
                ["bookingCode"] = booking.BookingCode,
                ["customerName"] = booking.Customer.FullName,
                ["previousStatus"] = oldStatus,
                ["currentStatus"] = booking.Status,
                ["updatedBy"] = caller.DisplayName
            },
            new List<AdminChatBotSuggestedLink>
            {
                new() { Label = "Xem Đơn đặt lịch", Path = "/quan-tri-hy-su-studio/don-dat-lich" }
            },
            MutatedData: true);
    }

    // ==================== 7. XÁC NHẬN THANH TOÁN / CỌC ====================
    private async Task<AdminChatBotToolResult> ConfirmPaymentDepositAsync(
        IDictionary<string, object>? args,
        AdminChatBotCallerContext caller)
    {
        if (!caller.HasPermission("BOOKING_UPDATE"))
        {
            return PermissionDeniedResult("BOOKING_UPDATE", "xác nhận giao dịch thanh toán / tiền cọc");
        }

        var bookingCode = GetString(args, "bookingCode")?.Trim().ToUpperInvariant();
        var paymentId = GetLong(args, "paymentId");
        var transactionCode = GetString(args, "transactionCode")?.Trim();
        var note = GetString(args, "note")?.Trim();

        Payment? payment = null;

        if (paymentId.HasValue)
        {
            payment = await _context.Payments
                .Include(p => p.Booking).ThenInclude(b => b.Customer)
                .FirstOrDefaultAsync(p => p.PaymentId == paymentId.Value);
        }
        else if (!string.IsNullOrWhiteSpace(transactionCode))
        {
            var txLower = transactionCode.ToLowerInvariant();
            payment = await _context.Payments
                .Include(p => p.Booking).ThenInclude(b => b.Customer)
                .FirstOrDefaultAsync(p => p.TransactionCode != null && p.TransactionCode.ToLower() == txLower);
        }
        else if (!string.IsNullOrWhiteSpace(bookingCode))
        {
            payment = await _context.Payments
                .Include(p => p.Booking).ThenInclude(b => b.Customer)
                .Where(p => p.Booking.BookingCode.ToUpper() == bookingCode && p.PaymentStatus == "PENDING")
                .OrderByDescending(p => p.CreatedAt)
                .FirstOrDefaultAsync();
        }

        if (payment == null)
        {
            return new AdminChatBotToolResult(
                new Dictionary<string, object>
                {
                    ["success"] = false,
                    ["message"] = "Không tìm thấy giao dịch đang chờ xác nhận khớp với thông tin cung cấp."
                },
                new List<AdminChatBotSuggestedLink>
                {
                    new() { Label = "Mở Thanh toán & Cọc", Path = "/quan-tri-hy-su-studio/thanh-toan" }
                });
        }

        if (payment.PaymentStatus == "PAID")
        {
            return new AdminChatBotToolResult(
                new Dictionary<string, object>
                {
                    ["success"] = true,
                    ["alreadyPaid"] = true,
                    ["paymentId"] = payment.PaymentId,
                    ["bookingCode"] = payment.Booking.BookingCode,
                    ["amount"] = payment.Amount,
                    ["message"] = "Giao dịch này đã ở trạng thái PAID trước đó."
                },
                new List<AdminChatBotSuggestedLink>
                {
                    new() { Label = "Xem Thanh toán & Cọc", Path = "/quan-tri-hy-su-studio/thanh-toan" }
                });
        }

        payment.PaymentStatus = "PAID";
        payment.PaymentDate ??= DateTime.UtcNow;
        if (!string.IsNullOrWhiteSpace(note))
        {
            payment.Note = string.IsNullOrWhiteSpace(payment.Note)
                ? $"[Xác nhận bởi {caller.DisplayName}]: {note}"
                : $"{payment.Note} | [Xác nhận bởi {caller.DisplayName}]: {note}";
        }

        // Nếu đơn đang PENDING thì tự chuyển sang CONFIRMED sau khi nhận cọc
        var bookingAutoConfirmed = false;
        if (payment.Booking.Status == "PENDING")
        {
            payment.Booking.Status = "CONFIRMED";
            payment.Booking.UpdatedAt = DateTime.UtcNow;
            bookingAutoConfirmed = true;
        }

        await _context.SaveChangesAsync();

        return new AdminChatBotToolResult(
            new Dictionary<string, object>
            {
                ["success"] = true,
                ["paymentId"] = payment.PaymentId,
                ["bookingCode"] = payment.Booking.BookingCode,
                ["customerName"] = payment.Booking.Customer.FullName,
                ["amountVnd"] = payment.Amount,
                ["paymentStatus"] = payment.PaymentStatus,
                ["bookingStatus"] = payment.Booking.Status,
                ["bookingAutoConfirmed"] = bookingAutoConfirmed,
                ["confirmedBy"] = caller.DisplayName
            },
            new List<AdminChatBotSuggestedLink>
            {
                new() { Label = "Xem Thanh toán & Cọc", Path = "/quan-tri-hy-su-studio/thanh-toan" },
                new() { Label = "Xem Đơn đặt lịch", Path = "/quan-tri-hy-su-studio/don-dat-lich" }
            },
            MutatedData: true);
    }

    // ==================== 8. CẬP NHẬT TRẠNG THÁI YÊU CẦU TƯ VẤN ====================
    private async Task<AdminChatBotToolResult> UpdateContactRequestStatusAsync(
        IDictionary<string, object>? args,
        AdminChatBotCallerContext caller)
    {
        var contactRequestId = GetLong(args, "contactRequestId");
        var newStatus = GetString(args, "newStatus")?.Trim().ToUpperInvariant() ?? string.Empty;

        if (!contactRequestId.HasValue || !ValidContactStatuses.Contains(newStatus))
        {
            return new AdminChatBotToolResult(
                new Dictionary<string, object>
                {
                    ["success"] = false,
                    ["message"] = "Cần cung cấp contactRequestId hợp lệ và newStatus thuộc: NEW, CONTACTED, DONE."
                },
                new List<AdminChatBotSuggestedLink>());
        }

        var contact = await _context.ContactRequests
            .FirstOrDefaultAsync(c => c.ContactRequestId == contactRequestId.Value);

        if (contact == null)
        {
            return new AdminChatBotToolResult(
                new Dictionary<string, object>
                {
                    ["success"] = false,
                    ["message"] = $"Không tìm thấy yêu cầu tư vấn #{contactRequestId.Value}."
                },
                new List<AdminChatBotSuggestedLink>
                {
                    new() { Label = "Mở Yêu cầu Tư vấn", Path = "/quan-tri-hy-su-studio/tu-van" }
                });
        }

        var oldStatus = contact.Status;
        contact.Status = newStatus;
        contact.HandledBy = caller.UserId;
        contact.HandledAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return new AdminChatBotToolResult(
            new Dictionary<string, object>
            {
                ["success"] = true,
                ["contactRequestId"] = contact.ContactRequestId,
                ["customerName"] = contact.Name,
                ["phone"] = contact.Phone ?? string.Empty,
                ["previousStatus"] = oldStatus,
                ["currentStatus"] = contact.Status,
                ["handledBy"] = caller.DisplayName
            },
            new List<AdminChatBotSuggestedLink>
            {
                new() { Label = "Xem Yêu cầu Tư vấn", Path = "/quan-tri-hy-su-studio/tu-van" }
            },
            MutatedData: true);
    }

    // ==================== 9. DUYỆT / ẨN ĐÁNH GIÁ KHÁCH HÀNG ====================
    private async Task<AdminChatBotToolResult> ModerateCustomerReviewAsync(
        IDictionary<string, object>? args,
        AdminChatBotCallerContext caller)
    {
        if (!caller.HasPermission("REVIEW_APPROVE"))
        {
            return PermissionDeniedResult("REVIEW_APPROVE", "duyệt hoặc ẩn đánh giá khách hàng");
        }

        var reviewId = GetLong(args, "reviewId");
        var isApproved = GetBool(args, "isApproved");

        if (!reviewId.HasValue || !isApproved.HasValue)
        {
            return new AdminChatBotToolResult(
                new Dictionary<string, object>
                {
                    ["success"] = false,
                    ["message"] = "Cần cung cấp đầy đủ reviewId và trạng thái duyệt (isApproved: true/false)."
                },
                new List<AdminChatBotSuggestedLink>());
        }

        var review = await _context.Reviews
            .Include(r => r.Customer)
            .Include(r => r.Booking)
            .FirstOrDefaultAsync(r => r.ReviewId == reviewId.Value);

        if (review == null)
        {
            return new AdminChatBotToolResult(
                new Dictionary<string, object>
                {
                    ["success"] = false,
                    ["message"] = $"Không tìm thấy đánh giá #{reviewId.Value}."
                },
                new List<AdminChatBotSuggestedLink>
                {
                    new() { Label = "Mở Duyệt đánh giá", Path = "/quan-tri-hy-su-studio/danh-gia" }
                });
        }

        review.IsApproved = isApproved.Value;
        review.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return new AdminChatBotToolResult(
            new Dictionary<string, object>
            {
                ["success"] = true,
                ["reviewId"] = review.ReviewId,
                ["bookingCode"] = review.Booking.BookingCode,
                ["customerName"] = review.Customer.FullName,
                ["rating"] = review.Rating,
                ["isApproved"] = review.IsApproved,
                ["moderatedBy"] = caller.DisplayName
            },
            new List<AdminChatBotSuggestedLink>
            {
                new() { Label = "Xem Duyệt đánh giá", Path = "/quan-tri-hy-su-studio/danh-gia" }
            },
            MutatedData: true);
    }

    // ==================== HELPERS ====================

    private static AdminChatBotToolResult PermissionDeniedResult(string requiredPermission, string actionLabel)
    {
        return new AdminChatBotToolResult(
            new Dictionary<string, object>
            {
                ["success"] = false,
                ["permissionDenied"] = true,
                ["requiredPermission"] = requiredPermission,
                ["message"] = $"Tài khoản hiện tại chưa được cấp quyền {requiredPermission} để {actionLabel}. Vui lòng liên hệ Quản trị viên (ADMIN)."
            },
            new List<AdminChatBotSuggestedLink>());
    }

    private static string? GetString(IDictionary<string, object>? args, string key)
    {
        if (args == null || !args.TryGetValue(key, out var raw) || raw == null) return null;
        if (raw is JsonElement je)
            return je.ValueKind == JsonValueKind.String ? je.GetString() : je.ToString();
        return raw.ToString();
    }

    private static int? GetInt(IDictionary<string, object>? args, string key)
    {
        if (args == null || !args.TryGetValue(key, out var raw) || raw == null) return null;
        if (raw is JsonElement je)
        {
            if (je.ValueKind == JsonValueKind.Number && je.TryGetInt32(out var val)) return val;
            if (je.ValueKind == JsonValueKind.Number && je.TryGetDouble(out var dbl)) return (int)dbl;
            if (je.ValueKind == JsonValueKind.String && int.TryParse(je.GetString(), out var parsed)) return parsed;
            return null;
        }
        return int.TryParse(raw.ToString(), out var result) ? result : null;
    }

    private static long? GetLong(IDictionary<string, object>? args, string key)
    {
        if (args == null || !args.TryGetValue(key, out var raw) || raw == null) return null;
        if (raw is JsonElement je)
        {
            if (je.ValueKind == JsonValueKind.Number && je.TryGetInt64(out var val)) return val;
            if (je.ValueKind == JsonValueKind.Number && je.TryGetDouble(out var dbl)) return (long)dbl;
            if (je.ValueKind == JsonValueKind.String && long.TryParse(je.GetString(), out var parsed)) return parsed;
            return null;
        }
        return long.TryParse(raw.ToString(), out var result) ? result : null;
    }

    private static bool? GetBool(IDictionary<string, object>? args, string key)
    {
        if (args == null || !args.TryGetValue(key, out var raw) || raw == null) return null;
        if (raw is bool b) return b;
        if (raw is JsonElement je)
        {
            if (je.ValueKind == JsonValueKind.True) return true;
            if (je.ValueKind == JsonValueKind.False) return false;
            if (je.ValueKind == JsonValueKind.String && bool.TryParse(je.GetString(), out var parsed)) return parsed;
            return null;
        }
        return bool.TryParse(raw.ToString(), out var result) ? result : null;
    }

    private static DateOnly? TryParseDateOnly(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return null;
        return DateOnly.TryParseExact(raw.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d)
            ? d
            : null;
    }
}
