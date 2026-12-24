using Microsoft.EntityFrameworkCore;
using StudioWeddingServer.DTOs.UserPageDTOs.ProfileDTOs;
using StudioWeddingServer.Models;

namespace StudioWeddingServer.Services.UserPageServices.ProfileServices;

public class ProfileService : IProfileService
{
    private readonly StudioWeddingDbContext _context;

    public ProfileService(StudioWeddingDbContext context)
    {
        _context = context;
    }

    public async Task<ProfileResponse> GetProfileAsync(Guid userId)
    {
        var user = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.UserId == userId);

        if (user == null)
        {
            return new ProfileResponse
            {
                Success = false,
                Message = "Không tìm thấy thông tin tài khoản."
            };
        }

        var customer = await _context.Customers
            .AsNoTracking()
            .Include(c => c.Bookings)
            .Include(c => c.Reviews)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (customer == null && !string.IsNullOrWhiteSpace(user.Phone))
        {
            customer = await _context.Customers
                .AsNoTracking()
                .Include(c => c.Bookings)
                .Include(c => c.Reviews)
                .FirstOrDefaultAsync(c => c.Phone == user.Phone && c.UserId == null);
        }

        return new ProfileResponse
        {
            Success = true,
            Message = "Lấy thông tin hồ sơ thành công.",
            Profile = new CustomerProfileDto
            {
                UserId = user.UserId,
                CustomerId = customer?.CustomerId,
                Username = user.Username,
                Email = user.Email,
                FullName = customer?.FullName ?? user.FullName ?? user.Username,
                Phone = customer?.Phone ?? user.Phone,
                Address = customer?.Address,
                DateOfBirth = customer?.DateOfBirth,
                Note = customer?.Note,
                CreatedAt = user.CreatedAt,
                TotalBookings = customer?.Bookings.Count ?? 0,
                CompletedBookings = customer?.Bookings.Count(b => b.Status == "COMPLETED") ?? 0,
                TotalReviews = customer?.Reviews.Count ?? 0
            }
        };
    }

    public async Task<ProfileResponse> UpdateProfileAsync(Guid userId, UpdateProfileRequest request)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
        if (user == null)
        {
            return new ProfileResponse
            {
                Success = false,
                Message = "Không tìm thấy tài khoản."
            };
        }

        var fullName = request.FullName.Trim();
        var phone = request.Phone.Trim();
        var address = string.IsNullOrWhiteSpace(request.Address) ? null : request.Address.Trim();
        var note = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim();
        var now = DateTime.UtcNow;

        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(phone))
        {
            return new ProfileResponse
            {
                Success = false,
                Message = "Vui lòng nhập đầy đủ họ tên và số điện thoại."
            };
        }

        var customer = await _context.Customers.FirstOrDefaultAsync(c => c.UserId == userId);

        var phoneOwner = await _context.Customers
            .FirstOrDefaultAsync(c => c.Phone == phone);

        if (phoneOwner != null && phoneOwner.UserId != null && phoneOwner.UserId != userId)
        {
            return new ProfileResponse
            {
                Success = false,
                Message = "Số điện thoại này đã được sử dụng bởi một tài khoản khác."
            };
        }

        user.FullName = fullName;
        user.Phone = phone;
        user.UpdatedAt = now;

        if (customer != null)
        {
            if (phoneOwner != null && phoneOwner.CustomerId != customer.CustomerId)
            {
                return new ProfileResponse
                {
                    Success = false,
                    Message = "Số điện thoại này đã tồn tại trong hệ thống khách hàng."
                };
            }

            customer.FullName = fullName;
            customer.Phone = phone;
            customer.Email = user.Email;
            customer.Address = address;
            customer.DateOfBirth = request.DateOfBirth;
            customer.Note = note;
            customer.UpdatedAt = now;
        }
        else if (phoneOwner != null && phoneOwner.UserId == null)
        {
            phoneOwner.UserId = userId;
            phoneOwner.FullName = fullName;
            phoneOwner.Email = user.Email;
            phoneOwner.Address = address;
            phoneOwner.DateOfBirth = request.DateOfBirth;
            phoneOwner.Note = note;
            phoneOwner.UpdatedAt = now;
        }
        else
        {
            _context.Customers.Add(new Customer
            {
                UserId = userId,
                FullName = fullName,
                Phone = phone,
                Email = user.Email,
                Address = address,
                DateOfBirth = request.DateOfBirth,
                Note = note,
                CreatedAt = now,
                UpdatedAt = now
            });
        }

        await _context.SaveChangesAsync();

        var refreshed = await GetProfileAsync(userId);
        refreshed.Message = "Cập nhật hồ sơ cá nhân thành công!";
        return refreshed;
    }

    public async Task<SimpleActionResponse> ChangePasswordAsync(Guid userId, ChangePasswordRequest request)
    {
        if (request.NewPassword != request.ConfirmPassword)
        {
            return new SimpleActionResponse
            {
                Success = false,
                Message = "Mật khẩu xác nhận không khớp với mật khẩu mới."
            };
        }

        if (request.NewPassword.Length < 6)
        {
            return new SimpleActionResponse
            {
                Success = false,
                Message = "Mật khẩu mới phải có ít nhất 6 ký tự."
            };
        }

        var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
        if (user == null)
        {
            return new SimpleActionResponse
            {
                Success = false,
                Message = "Không tìm thấy tài khoản."
            };
        }

        if (!BCrypt.Net.BCrypt.Verify(request.CurrentPassword, user.PasswordHash))
        {
            return new SimpleActionResponse
            {
                Success = false,
                Message = "Mật khẩu hiện tại không chính xác."
            };
        }

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        user.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return new SimpleActionResponse
        {
            Success = true,
            Message = "Đổi mật khẩu thành công!"
        };
    }
}
