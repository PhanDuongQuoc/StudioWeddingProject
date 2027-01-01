using StudioWeddingServer.DTOs.AdminPageDTOs;
using StudioWeddingServer.Tools.AdminPage;

namespace StudioWeddingServer.Services.AdminPageServices.AdminAuthServices;

public interface IAdminAuthService
{
    Task<AdminLoginResponse> LoginAsync(AdminLoginRequest request);
    Task<AdminMeResponse> GetMeAsync(Guid userId);
    Task<AdminChatBotCallerContext> ResolveChatBotCallerAsync(Guid userId);
}
