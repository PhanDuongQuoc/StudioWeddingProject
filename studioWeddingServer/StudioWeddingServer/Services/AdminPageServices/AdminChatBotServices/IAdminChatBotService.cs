using StudioWeddingServer.DTOs.AdminPageDTOs;
using StudioWeddingServer.Tools.AdminPage;

namespace StudioWeddingServer.Services.AdminPageServices.AdminChatBotServices;

public interface IAdminChatBotService
{
    /// <summary>
    /// Hàm rút gọn nhận 1 tin nhắn từ tài khoản quản trị và trả về câu trả lời text
    /// </summary>
    Task<string> SendMessage(string message, AdminChatBotCallerContext caller);

    /// <summary>
    /// Hàm đầy đủ hỗ trợ lịch sử hội thoại, YAML rules Admin, 9 Tool vận hành có kiểm tra RBAC
    /// </summary>
    Task<AdminChatBotResponse> SendMessageAsync(AdminChatBotRequest request, AdminChatBotCallerContext caller);

    /// <summary>
    /// Lấy lời chào và câu hỏi gợi ý từ Configurations/AdminPage/chatbot-admin.yml
    /// </summary>
    AdminChatBotConfigResponse GetConfig();
}
