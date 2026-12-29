namespace StudioWeddingServer.DTOs.AdminPageDTOs;

public class AdminAccountRowDto
{
    public Guid UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<long> RoleIds { get; set; } = new();
    public List<string> RoleNames { get; set; } = new();
    public bool IsCurrentUser { get; set; }
}

public class CreateAdminAccountRequest
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public string? Phone { get; set; }
    public List<long> RoleIds { get; set; } = new();
    public bool IsActive { get; set; } = true;
}

public class UpdateAccountRolesRequest
{
    public List<long> RoleIds { get; set; } = new();
}

public class UpdateAccountStatusRequest
{
    public bool IsActive { get; set; }
}

public class ResetAccountPasswordRequest
{
    public string NewPassword { get; set; } = string.Empty;
}

public class AdminPermissionItemDto
{
    public long PermissionId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string GroupKey { get; set; } = string.Empty;
    public string GroupLabel { get; set; } = string.Empty;
}

public class AdminRoleDetailDto
{
    public long RoleId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsSystemRole { get; set; }
    public bool CanEditPermissions { get; set; }
    public int UserCount { get; set; }
    public List<long> PermissionIds { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}

public class UpdateRolePermissionsRequest
{
    public string? Description { get; set; }
    public List<long> PermissionIds { get; set; } = new();
}
