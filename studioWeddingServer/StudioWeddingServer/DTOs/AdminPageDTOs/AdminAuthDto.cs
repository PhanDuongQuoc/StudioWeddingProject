using System.ComponentModel.DataAnnotations;

namespace StudioWeddingServer.DTOs.AdminPageDTOs;

public class AdminLoginRequest
{
    [Required(ErrorMessage = "Vui lòng nhập email hoặc tên đăng nhập")]
    public string Identifier { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
    public string Password { get; set; } = string.Empty;
}

public class AdminUserInfoDto
{
    public Guid UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Phone { get; set; }
}

public class AdminBadgeSummaryDto
{
    public int PendingBookings { get; set; }
    public int PendingPayments { get; set; }
    public int PendingReviews { get; set; }
    public int NewContacts { get; set; }
}

public class AdminLoginResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string AccessToken { get; set; } = string.Empty;
    public string TokenType { get; set; } = "Bearer";
    public AdminUserInfoDto? User { get; set; }
    public List<string> Roles { get; set; } = new();
    public List<string> Permissions { get; set; } = new();
}

public class AdminMeResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public AdminUserInfoDto? User { get; set; }
    public List<string> Roles { get; set; } = new();
    public List<string> Permissions { get; set; } = new();
    public AdminBadgeSummaryDto Badges { get; set; } = new();
}
