using StudioWeddingServer.DTOs.UserPageDTOs.ChatbotDTOs;

namespace StudioWeddingServer.Services.UserPageServices.ChatbotServices;

public interface IChatBotUserService
{
    /// <summary>
    /// Hàm rút gọn nhận 1 tin nhắn và trả về câu trả lời text (phù hợp gọi nhanh)
    /// </summary>
    Task<string> SendMessage(string message);

    /// <summary>
    /// Hàm đầy đủ hỗ trợ lịch sử hội thoại, YAML rules, Tool Calling và trả về link gợi ý
    /// </summary>
    Task<ChatBotUserResponse> SendMessageAsync(ChatBotUserRequest request);

    /// <summary>
    /// Lấy cấu hình lời chào và câu hỏi gợi ý từ file Configurations/UserPage/chatbot-user.yml
    /// </summary>
    ChatBotUserConfigResponse GetConfig();
}
