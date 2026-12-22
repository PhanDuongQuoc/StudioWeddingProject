using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudioWeddingServer.DTOs.AdminPageDTOs;
using StudioWeddingServer.Models;

namespace StudioWeddingServer.Controllers.AdminPageControllers;

[ApiController]
[Route("api/admin/review")]
[Authorize(Roles = "ADMIN,STAFF,Admin,Staff")]
public class AdminReviewController : ControllerBase
{
    private readonly StudioWeddingDbContext _context;

    public AdminReviewController(StudioWeddingDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<PagedAdminResponse<AdminReviewRowDto>>> GetReviews(
        [FromQuery] string? approval = "ALL", // ALL | PENDING | APPROVED
        [FromQuery] short? rating = null,
        [FromQuery] string? search = null,
        [FromQuery] string? sortBy = "createdAt",
        [FromQuery] string? sortDir = "desc",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12)
    {
        if (page < 1) page = 1;
        if (pageSize <= 0 || pageSize > 50) pageSize = 12;

        var query = _context.Reviews
            .AsNoTracking()
            .Include(r => r.Customer)
            .Include(r => r.Booking)
                .ThenInclude(b => b.BookingItems)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(approval))
        {
            var ap = approval.Trim().ToUpper();
            if (ap == "PENDING") query = query.Where(r => !r.IsApproved);
            else if (ap == "APPROVED") query = query.Where(r => r.IsApproved);
        }

        if (rating.HasValue && rating.Value >= 1 && rating.Value <= 5)
        {
            query = query.Where(r => r.Rating == rating.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(r =>
                r.Customer.FullName.ToLower().Contains(term) ||
                r.Booking.BookingCode.ToLower().Contains(term) ||
                (r.Title != null && r.Title.ToLower().Contains(term)) ||
                (r.Comment != null && r.Comment.ToLower().Contains(term)));
        }

        var totalItems = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

        bool asc = string.Equals(sortDir, "asc", StringComparison.OrdinalIgnoreCase);
        query = (sortBy?.Trim().ToLower()) switch
        {
            "rating" => asc ? query.OrderBy(r => r.Rating) : query.OrderByDescending(r => r.Rating),
            "customername" => asc ? query.OrderBy(r => r.Customer.FullName) : query.OrderByDescending(r => r.Customer.FullName),
            "bookingcode" => asc ? query.OrderBy(r => r.Booking.BookingCode) : query.OrderByDescending(r => r.Booking.BookingCode),
            "isapproved" => asc ? query.OrderBy(r => r.IsApproved) : query.OrderByDescending(r => r.IsApproved),
            _ => asc ? query.OrderBy(r => r.CreatedAt) : query.OrderByDescending(r => r.CreatedAt)
        };

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new AdminReviewRowDto
            {
                ReviewId = r.ReviewId,
                BookingId = r.BookingId,
                BookingCode = r.Booking.BookingCode,
                CustomerName = r.Customer.FullName,
                CustomerPhone = r.Customer.Phone,
                Rating = r.Rating,
                Title = r.Title,
                Comment = r.Comment,
                IsApproved = r.IsApproved,
                CreatedAt = r.CreatedAt,
                BookedItems = r.Booking.BookingItems.Select(bi => bi.ItemName).ToList()
            })
            .ToListAsync();

        return Ok(new PagedAdminResponse<AdminReviewRowDto>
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

    [HttpPut("{reviewId:long}/approval")]
    public async Task<IActionResult> SetApproval(long reviewId, [FromBody] UpdateReviewApprovalRequest request)
    {
        var review = await _context.Reviews.FirstOrDefaultAsync(r => r.ReviewId == reviewId);
        if (review == null)
        {
            return NotFound(new { success = false, message = "Không tìm thấy đánh giá." });
        }

        review.IsApproved = request.IsApproved;
        review.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return Ok(new
        {
            success = true,
            message = request.IsApproved ? "Đã duyệt hiển thị đánh giá công khai!" : "Đã ẩn đánh giá khỏi trang người dùng."
        });
    }

    [HttpDelete("{reviewId:long}")]
    public async Task<IActionResult> DeleteReview(long reviewId)
    {
        var review = await _context.Reviews.FirstOrDefaultAsync(r => r.ReviewId == reviewId);
        if (review == null)
        {
            return NotFound(new { success = false, message = "Không tìm thấy đánh giá." });
        }

        _context.Reviews.Remove(review);
        await _context.SaveChangesAsync();

        return Ok(new { success = true, message = "Đã xóa đánh giá." });
    }
}
