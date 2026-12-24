using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudioWeddingServer.DTOs.AdminPageDTOs;
using StudioWeddingServer.Models;

namespace StudioWeddingServer.Controllers.AdminPageControllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "ADMIN,STAFF,Admin,Staff")]
public class AdminCustomerContactController : ControllerBase
{
    private static readonly HashSet<string> ValidContactStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "NEW", "CONTACTED", "IN_PROGRESS", "RESOLVED", "CLOSED"
    };

    private readonly StudioWeddingDbContext _context;

    public AdminCustomerContactController(StudioWeddingDbContext context)
    {
        _context = context;
    }

    [HttpGet("customer")]
    public async Task<ActionResult<PagedAdminResponse<AdminCustomerRowDto>>> GetCustomers(
        [FromQuery] string? search = null,
        [FromQuery] string? sortBy = "createdAt",
        [FromQuery] string? sortDir = "desc",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 15)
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
        query = (sortBy?.Trim().ToLower()) switch
        {
            "fullname" => asc ? query.OrderBy(c => c.FullName) : query.OrderByDescending(c => c.FullName),
            "phone" => asc ? query.OrderBy(c => c.Phone) : query.OrderByDescending(c => c.Phone),
            "totalbookings" => asc ? query.OrderBy(c => c.Bookings.Count) : query.OrderByDescending(c => c.Bookings.Count),
            "totalspent" => asc
                ? query.OrderBy(c => c.Bookings.SelectMany(b => b.Payments).Where(p => p.PaymentStatus == "PAID").Sum(p => p.Amount))
                : query.OrderByDescending(c => c.Bookings.SelectMany(b => b.Payments).Where(p => p.PaymentStatus == "PAID").Sum(p => p.Amount)),
            _ => asc ? query.OrderBy(c => c.CreatedAt) : query.OrderByDescending(c => c.CreatedAt)
        };

        var rows = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var items = rows.Select(c => new AdminCustomerRowDto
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
        }).ToList();

        return Ok(new PagedAdminResponse<AdminCustomerRowDto>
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

    [HttpGet("contact-request")]
    public async Task<ActionResult<PagedAdminResponse<AdminContactRowDto>>> GetContactRequests(
        [FromQuery] string? status = "ALL",
        [FromQuery] string? search = null,
        [FromQuery] string? sortBy = "createdAt",
        [FromQuery] string? sortDir = "desc",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 15)
    {
        if (page < 1) page = 1;
        if (pageSize <= 0 || pageSize > 50) pageSize = 15;

        var query = _context.ContactRequests
            .AsNoTracking()
            .Include(c => c.HandledByNavigation)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) && status.ToUpper() != "ALL")
        {
            var st = status.Trim().ToUpper();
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
        query = (sortBy?.Trim().ToLower()) switch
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

        return Ok(new PagedAdminResponse<AdminContactRowDto>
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

    [HttpPut("contact-request/{contactRequestId:long}/status")]
    public async Task<IActionResult> UpdateContactStatus(long contactRequestId, [FromBody] UpdateContactStatusRequest request)
    {
        var nextStatus = request.Status?.Trim().ToUpper() ?? string.Empty;
        if (!ValidContactStatuses.Contains(nextStatus))
        {
            return BadRequest(new { success = false, message = "Trạng thái yêu cầu tư vấn không hợp lệ." });
        }

        var entity = await _context.ContactRequests.FirstOrDefaultAsync(c => c.ContactRequestId == contactRequestId);
        if (entity == null)
        {
            return NotFound(new { success = false, message = "Không tìm thấy yêu cầu tư vấn." });
        }

        var rawUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (Guid.TryParse(rawUserId, out var staffId))
        {
            entity.HandledBy = staffId;
        }
        entity.Status = nextStatus;
        entity.HandledAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(new { success = true, message = "Cập nhật trạng thái tư vấn thành công!" });
    }
}
