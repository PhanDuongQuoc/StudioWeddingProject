using Microsoft.EntityFrameworkCore;
using StudioWeddingServer.DTOs.UserPageDTOs.ReviewDTOs;
using StudioWeddingServer.Models;

namespace StudioWeddingServer.Services.UserPageServices.ReviewServices;

public class ReviewService : IReviewService
{
    private readonly StudioWeddingDbContext _context;

    public ReviewService(StudioWeddingDbContext context)
    {
        _context = context;
    }

    public async Task<ReviewActionResponse> CreateReviewAsync(Guid userId, CreateReviewRequest request)
    {
        if (request.Rating < 1 || request.Rating > 5)
        {
            return new ReviewActionResponse
            {
                Success = false,
                Message = "Điểm đánh giá phải nằm trong khoảng từ 1 đến 5 sao."
            };
        }

        if (string.IsNullOrWhiteSpace(request.Comment))
        {
            return new ReviewActionResponse
            {
                Success = false,
                Message = "Vui lòng nhập nội dung nhận xét của bạn."
            };
        }

        var booking = await _context.Bookings
            .Include(b => b.Customer)
            .Include(b => b.Review)
            .Include(b => b.BookingItems)
            .FirstOrDefaultAsync(b => b.BookingId == request.BookingId && b.Customer.UserId == userId);

        if (booking == null)
        {
            return new ReviewActionResponse
            {
                Success = false,
                Message = "Không tìm thấy đơn đặt lịch thuộc tài khoản của bạn."
            };
        }

        if (booking.Status != "COMPLETED")
        {
            return new ReviewActionResponse
            {
                Success = false,
                Message = "Bạn chỉ có thể viết đánh giá sau khi đơn đặt lịch đã hoàn thành."
            };
        }

        if (booking.Review != null)
        {
            return new ReviewActionResponse
            {
                Success = false,
                Message = "Đơn đặt lịch này đã được đánh giá trước đó."
            };
        }

        var now = DateTime.UtcNow;
        var review = new Review
        {
            CustomerId = booking.CustomerId,
            BookingId = booking.BookingId,
            Rating = request.Rating,
            Title = string.IsNullOrWhiteSpace(request.Title) ? null : request.Title.Trim(),
            Comment = request.Comment.Trim(),
            IsApproved = false,
            CreatedAt = now,
            UpdatedAt = now
        };

        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();

        return new ReviewActionResponse
        {
            Success = true,
            Message = "Cảm ơn bạn đã gửi đánh giá! Đánh giá của bạn sẽ hiển thị công khai sau khi Studio duyệt.",
            Review = new PublicReviewItemDto
            {
                ReviewId = review.ReviewId,
                CustomerName = booking.Customer.FullName,
                Rating = review.Rating,
                Title = review.Title,
                Comment = review.Comment,
                CreatedAt = review.CreatedAt,
                BookedItemNames = booking.BookingItems.Select(i => i.ItemName).ToList()
            }
        };
    }

    public async Task<ReviewListResponseDto> GetPublicReviewsAsync(
        long? packageId,
        long? serviceId,
        short? rating,
        int page = 1,
        int pageSize = 6)
    {
        if (page < 1) page = 1;
        if (pageSize <= 0 || pageSize > 50) pageSize = 6;

        var baseQuery = _context.Reviews
            .AsNoTracking()
            .Where(r => r.IsApproved);

        if (packageId.HasValue)
        {
            baseQuery = baseQuery.Where(r => r.Booking.BookingItems.Any(bi => bi.PackageId == packageId.Value));
        }

        if (serviceId.HasValue)
        {
            baseQuery = baseQuery.Where(r => r.Booking.BookingItems.Any(bi => bi.ServiceId == serviceId.Value));
        }

        var ratingGroups = await baseQuery
            .GroupBy(r => r.Rating)
            .Select(g => new { Star = g.Key, Count = g.Count() })
            .ToListAsync();

        var totalApproved = ratingGroups.Sum(x => x.Count);
        var avgRating = totalApproved > 0
            ? Math.Round(ratingGroups.Sum(x => x.Star * x.Count) / (double)totalApproved, 1)
            : 0.0;

        var breakdown = Enumerable.Range(1, 5)
            .Reverse()
            .Select(star => new RatingBreakdownDto
            {
                Star = (short)star,
                Count = ratingGroups.FirstOrDefault(g => g.Star == star)?.Count ?? 0
            })
            .ToList();

        var filteredQuery = baseQuery;
        if (rating.HasValue && rating.Value >= 1 && rating.Value <= 5)
        {
            filteredQuery = filteredQuery.Where(r => r.Rating == rating.Value);
        }

        var totalItems = await filteredQuery.CountAsync();
        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

        var items = await filteredQuery
            .OrderByDescending(r => r.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new PublicReviewItemDto
            {
                ReviewId = r.ReviewId,
                CustomerName = r.Customer.FullName,
                Rating = r.Rating,
                Title = r.Title,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt,
                BookedItemNames = r.Booking.BookingItems
                    .Select(bi => bi.ItemName)
                    .ToList()
            })
            .ToListAsync();

        return new ReviewListResponseDto
        {
            Success = true,
            Message = "Lấy danh sách đánh giá thành công.",
            AverageRating = avgRating,
            TotalApprovedReviews = totalApproved,
            RatingBreakdown = breakdown,
            Items = items,
            TotalItems = totalItems,
            Page = page,
            PageSize = pageSize,
            TotalPages = totalPages
        };
    }
}
