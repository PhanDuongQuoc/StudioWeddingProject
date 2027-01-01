using Microsoft.EntityFrameworkCore;
using StudioWeddingServer.DTOs.AdminPageDTOs;
using StudioWeddingServer.Exceptions;
using StudioWeddingServer.Models;

namespace StudioWeddingServer.Services.AdminPageServices.AdminCustomerContactServices;

public class AdminCustomerContactService : IAdminCustomerContactService
{
    private static readonly HashSet<string> ValidContactStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "NEW", "CONTACTED", "IN_PROGRESS", "RESOLVED", "CLOSED"
    };

    private readonly StudioWeddingDbContext _context;

    public AdminCustomerContactService(StudioWeddingDbContext context)
    {
        _context = context;
    }

    public async Task<PagedAdminResponse<AdminCustomerRowDto>> GetCustomersAsync(
        string? search, string? sortBy, string? sortDir, int page, int pageSize)
    {
        if (page < 1) page = 1;
        if (pageSize <= 0 || pageSize > 50) pageSize = 15;

        var query = _context.Customers
            .AsNoTracking()
            .Include(c => c.Bookings)
                .ThenInclude(b => b.Payments)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(c =>
                c.FullName.ToLower().Contains(term) ||
                c.Phone.ToLower().Contains(term) ||
                (c.Email != null && c.Email.ToLower().Contains(term)));
        }

        var totalItems = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

        bool asc = string.Equals(sortDir, "asc", StringComparison.OrdinalIgnoreCase);
        query = (sortBy?.Trim().ToLowerInvariant()) switch
        {
            "fullname" => asc ? query.OrderBy(c => c.FullName) : query.OrderByDescending(c => c.FullName),
            "phone" => asc ? query.OrderBy(c => c.Phone) : query.OrderByDescending(c => c.Phone),
            "totalbookings" => asc ? query.OrderBy(c => c.Bookings.Count) : query.OrderByDescending(c => c.Bookings.Count),
            "totalspent" => asc
                ? query.OrderBy(c => c.Bookings.SelectMany(b => b.Payments).Where(p => p.PaymentStatus == "PAID").Sum(p => p.Amount))
                : query.OrderByDescending(c => c.Bookings.SelectMany(b => b.Payments).Where(p => p.PaymentStatus == "PAID").Sum(p => p.Amount)),
            _ => asc ? query.OrderBy(c => c.CreatedAt) : query.OrderByDescending(c => c.CreatedAt)
        };

        var rows = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return new PagedAdminResponse<AdminCustomerRowDto>
        {
            Success = true,
            Message = "Thành công.",
            Items = rows.Select(c => new AdminCustomerRowDto
            {
                CustomerId = c.CustomerId,
                UserId = c.UserId,
                FullName = c.FullName,
                Phone = c.Phone,
                Email = c.Email,
                Address = c.Address,
                DateOfBirth = c.DateOfBirth,
                Note = c.Note,
                TotalBookings = c.Bookings.Count,
                TotalSpent = c.Bookings
                    .SelectMany(b => b.Payments)
                    .Where(p => p.PaymentStatus == "PAID")
                    .Sum(p => p.Amount),
                CreatedAt = c.CreatedAt
            }).ToList(),
            TotalItems = totalItems,
            Page = page,
            PageSize = pageSize,
            TotalPages = totalPages
        };
    }

    public async Task<PagedAdminResponse<AdminContactRowDto>> GetContactRequestsAsync(
        string? status, string? search, string? sortBy, string? sortDir, int page, int pageSize)
    {
        if (page < 1) page = 1;
        if (pageSize <= 0 || pageSize > 50) pageSize = 15;

        var query = _context.ContactRequests
            .AsNoTracking()
            .Include(c => c.HandledByNavigation)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) && !status.Equals("ALL", StringComparison.OrdinalIgnoreCase))
        {
            var st = status.Trim().ToUpperInvariant();
            query = query.Where(c => c.Status == st);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(c =>
                c.Name.ToLower().Contains(term) ||
                (c.Phone != null && c.Phone.ToLower().Contains(term)) ||
                (c.Email != null && c.Email.ToLower().Contains(term)) ||
                c.Message.ToLower().Contains(term));
        }

        var totalItems = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

        bool asc = string.Equals(sortDir, "asc", StringComparison.OrdinalIgnoreCase);
        query = (sortBy?.Trim().ToLowerInvariant()) switch
        {
            "name" => asc ? query.OrderBy(c => c.Name) : query.OrderByDescending(c => c.Name),
            "status" => asc ? query.OrderBy(c => c.Status) : query.OrderByDescending(c => c.Status),
            "handledat" => asc ? query.OrderBy(c => c.HandledAt) : query.OrderByDescending(c => c.HandledAt),
            _ => asc ? query.OrderBy(c => c.CreatedAt) : query.OrderByDescending(c => c.CreatedAt)
        };

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new AdminContactRowDto
            {
                ContactRequestId = c.ContactRequestId,
                Name = c.Name,
                Phone = c.Phone,
                Email = c.Email,
                Subject = c.Subject,
                Message = c.Message,
                Status = c.Status,
                HandledByName = c.HandledByNavigation != null
                    ? (c.HandledByNavigation.FullName ?? c.HandledByNavigation.Username)
                    : null,
                HandledAt = c.HandledAt,
                CreatedAt = c.CreatedAt
            })
            .ToListAsync();

        return new PagedAdminResponse<AdminContactRowDto>
        {
            Success = true,
            Message = "Thành công.",
            Items = items,
            TotalItems = totalItems,
            Page = page,
            PageSize = pageSize,
            TotalPages = totalPages
        };
    }

    public async Task UpdateContactStatusAsync(long contactRequestId, UpdateContactStatusRequest request, Guid? staffId)
    {
        var nextStatus = request.Status?.Trim().ToUpperInvariant() ?? string.Empty;
        if (!ValidContactStatuses.Contains(nextStatus))
            throw new BadRequestException("Trạng thái yêu cầu tư vấn không hợp lệ.");

        var entity = await _context.ContactRequests.FirstOrDefaultAsync(c => c.ContactRequestId == contactRequestId)
            ?? throw new NotFoundException("Không tìm thấy yêu cầu tư vấn.");

        if (staffId.HasValue)
            entity.HandledBy = staffId.Value;

        entity.Status = nextStatus;
        entity.HandledAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
    }
}
