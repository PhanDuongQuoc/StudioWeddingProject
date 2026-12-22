using System.ComponentModel.DataAnnotations;

namespace StudioWeddingServer.DTOs.UserPageDTOs.ProfileDTOs;

public class CustomerProfileDto
{
    public Guid UserId { get; set; }
    public long? CustomerId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; }
    public int TotalBookings { get; set; }
    public int CompletedBookings { get; set; }
    public int TotalReviews { get; set; }
}

public class ProfileResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public CustomerProfileDto? Profile { get; set; }
}

public class UpdateProfileRequest
{
    [Required(ErrorMessage = "Họ và tên không được để trống")]
    [MaxLength(150, ErrorMessage = "Họ và tên tối đa 150 ký tự")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Số điện thoại không được để trống")]
    [MaxLength(20, ErrorMessage = "Số điện thoại tối đa 20 ký tự")]
    public string Phone { get; set; } = string.Empty;

    public string? Address { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? Note { get; set; }
}

public class ChangePasswordRequest
{
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu hiện tại")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu mới")]
    [MinLength(6, ErrorMessage = "Mật khẩu mới phải có ít nhất 6 ký tự")]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng xác nhận mật khẩu mới")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class SimpleActionResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
}
