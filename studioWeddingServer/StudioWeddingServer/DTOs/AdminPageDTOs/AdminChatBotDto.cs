namespace StudioWeddingServer.DTOs.AdminPageDTOs;

public class AdminChatBotHistoryItem
{
    /// <summary>
    /// "user" hoặc "model"
    /// </summary>
    public string Role { get; set; } = "user";

    public string Text { get; set; } = string.Empty;
}

public class AdminChatBotRequest
{
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Lịch sử hội thoại trước đó (tuỳ chọn)
    /// </summary>
    public List<AdminChatBotHistoryItem>? History { get; set; }
}

public class AdminChatBotSuggestedLink
{
    public string Label { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
}

public class AdminChatBotResponse
{
    public string Answer { get; set; } = string.Empty;
    public List<AdminChatBotSuggestedLink> SuggestedLinks { get; set; } = new();
    public List<string> ToolsUsed { get; set; } = new();

    /// <summary>
    /// True nếu lượt hội thoại có thực thi hành động ghi/cập nhật DB (để Frontend tự làm mới badge sidebar)
    /// </summary>
    public bool ActionExecuted { get; set; }
}

public class AdminChatBotConfigResponse
{
    public string BotName { get; set; } = string.Empty;
    public string WelcomeMessage { get; set; } = string.Empty;
    public List<string> SuggestedQuestions { get; set; } = new();
    public string Model { get; set; } = string.Empty;
}
