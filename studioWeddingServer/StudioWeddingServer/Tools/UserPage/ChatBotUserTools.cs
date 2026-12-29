using System.Globalization;
using System.Text.Json;
using Google.GenAI.Types;
using Microsoft.EntityFrameworkCore;
using StudioWeddingServer.DTOs.UserPageDTOs.ChatbotDTOs;
using StudioWeddingServer.Models;

namespace StudioWeddingServer.Tools.UserPage;

public record ChatBotUserToolResult(
    Dictionary<string, object> Payload,
    List<ChatBotUserSuggestedLink> SuggestedLinks
);

/// <summary>
/// Khai báo & thực thi các Tool (Function Calling) cho Chatbot trang User.
/// Muốn thêm hành động mới cho Chatbot User:
///   1) Khai báo thêm FunctionDeclaration trong GetToolDeclarations()
///   2) Thêm nhánh switch và hàm xử lý trong ExecuteAsync()
/// </summary>
public class ChatBotUserTools
{
    private readonly StudioWeddingDbContext _context;

    public ChatBotUserTools(StudioWeddingDbContext context)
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
                    new FunctionDeclaration
                    {
                        Name = "get_wedding_packages",
                        Description = "Tra cứu danh sách các gói cưới trọn gói đang mở bán tại Hỷ Sự Studio, kèm giá và các dịch vụ đi kèm.",
                        Parameters = new Schema
                        {
                            Type = Google.GenAI.Types.Type.Object,
                            Properties = new Dictionary<string, Schema>
                            {
                                ["keyword"] = new Schema
                                {
                                    Type = Google.GenAI.Types.Type.String,
                                    Description = "Từ khóa tìm tên hoặc mô tả gói cưới (ví dụ: VIP, Tiêu chuẩn, Cao cấp, Hong Kong)."
                                },
                                ["maxBudget"] = new Schema
                                {
                                    Type = Google.GenAI.Types.Type.Number,
                                    Description = "Ngân sách tối đa tính bằng VND (ví dụ: 20000000 cho 20 triệu)."
                                }
                            }
                        }
                    },
                    new FunctionDeclaration
                    {
                        Name = "get_wedding_services",
                        Description = "Tra cứu danh sách các dịch vụ cưới lẻ (chụp ảnh, makeup, thuê váy cưới, quay phim...) và bảng giá hiện hành.",
                        Parameters = new Schema
                        {
                            Type = Google.GenAI.Types.Type.Object,
                            Properties = new Dictionary<string, Schema>
                            {
                                ["keyword"] = new Schema
                                {
                                    Type = Google.GenAI.Types.Type.String,
                                    Description = "Từ khóa dịch vụ cần tìm (ví dụ: makeup, váy cưới, phóng sự, pre-wedding)."
                                },
                                ["maxPrice"] = new Schema
                                {
                                    Type = Google.GenAI.Types.Type.Number,
                                    Description = "Mức giá tối đa tính bằng VND."
                                }
                            }
                        }
                    },
                    new FunctionDeclaration
                    {
                        Name = "get_featured_albums",
                        Description = "Lấy danh sách các album ảnh cưới nổi bật của studio để giới thiệu phong cách và concept chụp.",
                        Parameters = new Schema
                        {
                            Type = Google.GenAI.Types.Type.Object,
                            Properties = new Dictionary<string, Schema>
                            {
                                ["keyword"] = new Schema
                                {
                                    Type = Google.GenAI.Types.Type.String,
                                    Description = "Từ khóa phong cách hoặc địa điểm (ví dụ: Hong Kong, Đà Lạt, Studio, Pre-wedding)."
                                }
                            }
                        }
                    },
                    new FunctionDeclaration
                    {
                        Name = "check_event_date_availability",
                        Description = "Kiểm tra một ngày cưới/chụp ảnh cụ thể hiện còn trống lịch nhận khách tại studio hay không.",
                        Parameters = new Schema
                        {
                            Type = Google.GenAI.Types.Type.Object,
                            Properties = new Dictionary<string, Schema>
                            {
                                ["eventDate"] = new Schema
                                {
                                    Type = Google.GenAI.Types.Type.String,
                                    Description = "Ngày cần kiểm tra theo định dạng YYYY-MM-DD (ví dụ: 2026-12-30)."
                                }
                            },
                            Required = new List<string> { "eventDate" }
                        }
                    },
                    new FunctionDeclaration
                    {
                        Name = "lookup_booking_status",
                        Description = "Tra cứu trạng thái đơn đặt lịch của khách hàng dựa vào mã đơn đặt lịch và số điện thoại.",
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
                                ["phone"] = new Schema
                                {
                                    Type = Google.GenAI.Types.Type.String,
                                    Description = "Số điện thoại khách dùng khi đặt lịch."
                                }
                            },
                            Required = new List<string> { "bookingCode", "phone" }
                        }
                    },
                    new FunctionDeclaration
                    {
                        Name = "create_consultation_request",
                        Description = "Lưu yêu cầu tư vấn của khách hàng trực tiếp vào hệ thống để chuyên viên Hỷ Sự Studio gọi lại hỗ trợ.",
                        Parameters = new Schema
                        {
                            Type = Google.GenAI.Types.Type.Object,
                            Properties = new Dictionary<string, Schema>
                            {
                                ["fullName"] = new Schema
                                {
                                    Type = Google.GenAI.Types.Type.String,
                                    Description = "Họ và tên khách hàng."
                                },
                                ["phone"] = new Schema
                                {
                                    Type = Google.GenAI.Types.Type.String,
                                    Description = "Số điện thoại liên hệ của khách hàng."
                                },
                                ["email"] = new Schema
                                {
                                    Type = Google.GenAI.Types.Type.String,
                                    Description = "Email của khách hàng (không bắt buộc)."
                                },
                                ["weddingDate"] = new Schema
                                {
                                    Type = Google.GenAI.Types.Type.String,
                                    Description = "Ngày cưới hoặc ngày chụp dự kiến (không bắt buộc)."
                                },
                                ["note"] = new Schema
                                {
                                    Type = Google.GenAI.Types.Type.String,
                                    Description = "Nhu cầu tư vấn, gói quan tâm, ngân sách hoặc ghi chú thêm."
                                }
                            },
                            Required = new List<string> { "fullName", "phone" }
                        }
                    }
                }
            }
        };
    }

    public async Task<ChatBotUserToolResult> ExecuteAsync(
        string toolName,
        IDictionary<string, object>? args)
    {
        return toolName switch
        {
            "get_wedding_packages" => await GetWeddingPackagesAsync(args),
            "get_wedding_services" => await GetWeddingServicesAsync(args),
            "get_featured_albums" => await GetFeaturedAlbumsAsync(args),
            "check_event_date_availability" => await CheckEventDateAvailabilityAsync(args),
            "lookup_booking_status" => await LookupBookingStatusAsync(args),
            "create_consultation_request" => await CreateConsultationRequestAsync(args),
            _ => new ChatBotUserToolResult(
                new Dictionary<string, object> { ["error"] = $"Tool '{toolName}' không tồn tại." },
                new List<ChatBotUserSuggestedLink>())
        };
    }

    // ==================== 1. TRA CỨU GÓI CƯỚI ====================
    private async Task<ChatBotUserToolResult> GetWeddingPackagesAsync(IDictionary<string, object>? args)
    {
        var keyword = GetString(args, "keyword");
        var maxBudget = GetDecimal(args, "maxBudget");

        var query = _context.Packages
            .AsNoTracking()
            .Where(p => p.IsActive)
            .Include(p => p.PackageServices)
                .ThenInclude(ps => ps.Service)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim().ToLower();
            query = query.Where(p =>
                p.Name.ToLower().Contains(kw) ||
                (p.Description != null && p.Description.ToLower().Contains(kw)));
        }

        if (maxBudget.HasValue && maxBudget.Value > 0)
        {
            query = query.Where(p => p.Price <= maxBudget.Value);
        }

        var packages = await query
            .OrderBy(p => p.Price)
            .Take(8)
            .Select(p => new
            {
                p.PackageId,
                p.Name,
                p.Slug,
                p.Price,
                p.Description,
                IncludedServices = p.PackageServices
                    .Where(ps => ps.Service != null)
                    .Select(ps => ps.Service.Name)
                    .ToList()
            })
            .ToListAsync();

        var links = new List<ChatBotUserSuggestedLink>
        {
            new() { Label = "Xem tất cả Gói cưới", Path = "/goi-cuoi" }
        };

        foreach (var pkg in packages.Take(3))
        {
            links.Add(new ChatBotUserSuggestedLink
            {
                Label = pkg.Name,
                Path = $"/goi-cuoi/{pkg.Slug}"
            });
        }

        return new ChatBotUserToolResult(
            new Dictionary<string, object>
            {
                ["count"] = packages.Count,
                ["packages"] = packages
            },
            links);
    }

    // ==================== 2. TRA CỨU DỊCH VỤ LẺ ====================
    private async Task<ChatBotUserToolResult> GetWeddingServicesAsync(IDictionary<string, object>? args)
    {
        var keyword = GetString(args, "keyword");
        var maxPrice = GetDecimal(args, "maxPrice");

        var query = _context.Services
            .AsNoTracking()
            .Where(s => s.IsActive)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim().ToLower();
            query = query.Where(s =>
                s.Name.ToLower().Contains(kw) ||
                (s.Description != null && s.Description.ToLower().Contains(kw)));
        }

        if (maxPrice.HasValue && maxPrice.Value > 0)
        {
            query = query.Where(s => s.Price <= maxPrice.Value);
        }

        var services = await query
            .OrderBy(s => s.Price)
            .Take(10)
            .Select(s => new
            {
                s.ServiceId,
                s.Name,
                s.Slug,
                s.Price,
                s.DurationMinutes,
                s.Description
            })
            .ToListAsync();

        var links = new List<ChatBotUserSuggestedLink>
        {
            new() { Label = "Xem tất cả Dịch vụ cưới", Path = "/dich-vu" }
        };

        foreach (var svc in services.Take(3))
        {
            links.Add(new ChatBotUserSuggestedLink
            {
                Label = svc.Name,
                Path = $"/dich-vu/{svc.Slug}"
            });
        }

        return new ChatBotUserToolResult(
            new Dictionary<string, object>
            {
                ["count"] = services.Count,
                ["services"] = services
            },
            links);
    }

    // ==================== 3. GỢI Ý ALBUM NỔI BẬT ====================
    private async Task<ChatBotUserToolResult> GetFeaturedAlbumsAsync(IDictionary<string, object>? args)
    {
        var keyword = GetString(args, "keyword");

        var query = _context.Albums
            .AsNoTracking()
            .Where(a => a.IsActive)
            .Include(a => a.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim().ToLower();
            query = query.Where(a =>
                a.Title.ToLower().Contains(kw) ||
                (a.Description != null && a.Description.ToLower().Contains(kw)) ||
                (a.Category != null && a.Category.Name.ToLower().Contains(kw)));
        }

        var albums = await query
            .OrderByDescending(a => a.IsFeatured)
            .ThenBy(a => a.DisplayOrder)
            .Take(6)
            .Select(a => new
            {
                a.AlbumId,
                a.Title,
                a.Slug,
                CategoryName = a.Category != null ? a.Category.Name : string.Empty,
                a.Description,
                PhotoCount = a.Photos.Count
            })
            .ToListAsync();

        var links = new List<ChatBotUserSuggestedLink>
        {
            new() { Label = "Thư viện Album ảnh cưới", Path = "/album" }
        };

        foreach (var album in albums.Take(3))
        {
            links.Add(new ChatBotUserSuggestedLink
            {
                Label = album.Title,
                Path = $"/album/{album.Slug}"
            });
        }

        return new ChatBotUserToolResult(
            new Dictionary<string, object>
            {
                ["count"] = albums.Count,
                ["albums"] = albums
            },
            links);
    }

    // ==================== 4. KIỂM TRA NGÀY TRỐNG LỊCH ====================
    private async Task<ChatBotUserToolResult> CheckEventDateAvailabilityAsync(IDictionary<string, object>? args)
    {
        var rawDate = GetString(args, "eventDate");

        if (string.IsNullOrWhiteSpace(rawDate) ||
            !DateOnly.TryParseExact(rawDate.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var targetDate))
        {
            return new ChatBotUserToolResult(
                new Dictionary<string, object>
                {
                    ["valid"] = false,
                    ["message"] = "Ngày chưa đúng định dạng YYYY-MM-DD. Vui lòng hỏi lại ngày tháng năm cụ thể."
                },
                new List<ChatBotUserSuggestedLink>());
        }

        var today = DateOnly.FromDateTime(DateTime.Now);
        if (targetDate < today)
        {
            return new ChatBotUserToolResult(
                new Dictionary<string, object>
                {
                    ["valid"] = false,
                    ["date"] = targetDate.ToString("yyyy-MM-dd"),
                    ["message"] = "Ngày này đã qua trong quá khứ."
                },
                new List<ChatBotUserSuggestedLink>());
        }

        const int maxBookingsPerDay = 3;
        var activeBookingsCount = await _context.Bookings
            .AsNoTracking()
            .CountAsync(b => b.EventDate == targetDate && b.Status != "CANCELLED");

        var remainingSlots = Math.Max(0, maxBookingsPerDay - activeBookingsCount);

        return new ChatBotUserToolResult(
            new Dictionary<string, object>
            {
                ["valid"] = true,
                ["date"] = targetDate.ToString("yyyy-MM-dd"),
                ["bookedCount"] = activeBookingsCount,
                ["maxCapacityPerDay"] = maxBookingsPerDay,
                ["remainingSlots"] = remainingSlots,
                ["isAvailable"] = remainingSlots > 0
            },
            new List<ChatBotUserSuggestedLink>
            {
                new() { Label = "Chọn gói & Đặt lịch ngay", Path = "/goi-cuoi" },
                new() { Label = "Liên hệ giữ lịch", Path = "/lien-he" }
            });
    }

    // ==================== 5. TRA CỨU ĐƠN ĐẶT LỊCH ====================
    private async Task<ChatBotUserToolResult> LookupBookingStatusAsync(IDictionary<string, object>? args)
    {
        var bookingCode = GetString(args, "bookingCode")?.Trim().ToUpper();
        var phone = NormalizePhone(GetString(args, "phone"));

        if (string.IsNullOrWhiteSpace(bookingCode) || string.IsNullOrWhiteSpace(phone))
        {
            return new ChatBotUserToolResult(
                new Dictionary<string, object>
                {
                    ["found"] = false,
                    ["message"] = "Cần đủ cả Mã đơn đặt lịch và Số điện thoại để bảo mật thông tin khách hàng."
                },
                new List<ChatBotUserSuggestedLink>
                {
                    new() { Label = "Trang Tra cứu đơn đặt", Path = "/tra-cuu-don" }
                });
        }

        var booking = await _context.Bookings
            .AsNoTracking()
            .Include(b => b.Customer)
            .Include(b => b.BookingItems)
            .Include(b => b.Payments)
            .FirstOrDefaultAsync(b => b.BookingCode.ToUpper() == bookingCode);

        if (booking == null || NormalizePhone(booking.Customer?.Phone) != phone)
        {
            return new ChatBotUserToolResult(
                new Dictionary<string, object>
                {
                    ["found"] = false,
                    ["message"] = "Không tìm thấy đơn đặt lịch khớp với mã đơn và số điện thoại đã cung cấp."
                },
                new List<ChatBotUserSuggestedLink>
                {
                    new() { Label = "Tra cứu đơn thủ công", Path = "/tra-cuu-don" }
                });
        }

        var paidAmount = booking.Payments
            .Where(p => p.PaymentStatus == "PAID")
            .Sum(p => p.Amount);

        return new ChatBotUserToolResult(
            new Dictionary<string, object>
            {
                ["found"] = true,
                ["bookingCode"] = booking.BookingCode,
                ["customerName"] = booking.Customer?.FullName ?? string.Empty,
                ["status"] = booking.Status,
                ["eventDate"] = booking.EventDate?.ToString("dd/MM/yyyy") ?? "Chưa chốt ngày",
                ["totalAmount"] = booking.TotalAmount,
                ["depositAmount"] = booking.DepositAmount,
                ["paidAmount"] = paidAmount,
                ["items"] = booking.BookingItems.Select(i => i.ItemName).ToList()
            },
            new List<ChatBotUserSuggestedLink>
            {
                new() { Label = "Trang Tra cứu đơn đặt", Path = "/tra-cuu-don" }
            });
    }

    // ==================== 6. TẠO YÊU CẦU TƯ VẤN ====================
    private async Task<ChatBotUserToolResult> CreateConsultationRequestAsync(IDictionary<string, object>? args)
    {
        var fullName = GetString(args, "fullName")?.Trim();
        var phone = GetString(args, "phone")?.Trim();
        var email = GetString(args, "email")?.Trim();
        var weddingDate = GetString(args, "weddingDate")?.Trim();
        var note = GetString(args, "note")?.Trim();

        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(phone))
        {
            return new ChatBotUserToolResult(
                new Dictionary<string, object>
                {
                    ["success"] = false,
                    ["message"] = "Vui lòng cung cấp đủ Họ tên và Số điện thoại để tạo yêu cầu tư vấn."
                },
                new List<ChatBotUserSuggestedLink>());
        }

        var messageText = string.IsNullOrWhiteSpace(weddingDate)
            ? (note ?? "Khách yêu cầu tư vấn qua Trợ lý AI Website.")
            : $"[Ngày cưới dự kiến: {weddingDate}] {note ?? "Khách yêu cầu tư vấn qua Trợ lý AI Website."}";

        var entity = new StudioWeddingServer.Models.ContactRequest
        {
            Name = fullName,
            Phone = phone,
            Email = string.IsNullOrWhiteSpace(email) ? null : email,
            Subject = "Tư vấn từ Trợ lý AI Trang Người Dùng",
            Message = messageText,
            Status = "NEW",
            CreatedAt = DateTime.UtcNow
        };

        _context.ContactRequests.Add(entity);
        await _context.SaveChangesAsync();

        return new ChatBotUserToolResult(
            new Dictionary<string, object>
            {
                ["success"] = true,
                ["contactRequestId"] = entity.ContactRequestId,
                ["message"] = "Đã lưu yêu cầu tư vấn thành công. Chuyên viên Hỷ Sự Studio sẽ sớm liên hệ với bạn."
            },
            new List<ChatBotUserSuggestedLink>
            {
                new() { Label = "Trang Liên hệ Studio", Path = "/lien-he" }
            });
    }

    // ==================== HELPER PARSE THAM SỐ TỪ GEMINI ====================

    private static string? GetString(IDictionary<string, object>? args, string key)
    {
        if (args == null || !args.TryGetValue(key, out var raw) || raw == null)
            return null;

        if (raw is JsonElement je)
            return je.ValueKind == JsonValueKind.String ? je.GetString() : je.ToString();

        return raw.ToString();
    }

    private static decimal? GetDecimal(IDictionary<string, object>? args, string key)
    {
        if (args == null || !args.TryGetValue(key, out var raw) || raw == null)
            return null;

        if (raw is JsonElement je)
        {
            if (je.ValueKind == JsonValueKind.Number && je.TryGetDecimal(out var dec)) return dec;
            if (je.ValueKind == JsonValueKind.String &&
                decimal.TryParse(je.GetString(), NumberStyles.Any, CultureInfo.InvariantCulture, out var parsed))
                return parsed;
            return null;
        }

        return decimal.TryParse(raw.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out var result)
            ? result
            : null;
    }

    private static string NormalizePhone(string? phone)
    {
        if (string.IsNullOrWhiteSpace(phone)) return string.Empty;
        return new string(phone.Where(char.IsDigit).ToArray());
    }
}
