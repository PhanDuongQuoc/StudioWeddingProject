namespace StudioWeddingServer.DTOs.UserPageDTOs.ChatbotDTOs;

public class ChatBotUserHistoryItem
{
    /// <summary>
    /// "user" hoặc "model"
    /// </summary>
    public string Role { get; set; } = "user";

    public string Text { get; set; } = string.Empty;
}

public class ChatBotUserRequest
{
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Lịch sử hội thoại trước đó (tuỳ chọn, gửi mảng rỗng hoặc bỏ qua nếu chat 1 lượt)
    /// </summary>
    public List<ChatBotUserHistoryItem>? History { get; set; }
}
