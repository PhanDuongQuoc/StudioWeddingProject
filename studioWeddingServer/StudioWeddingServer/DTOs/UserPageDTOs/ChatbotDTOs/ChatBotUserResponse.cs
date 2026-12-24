namespace StudioWeddingServer.DTOs.UserPageDTOs.ChatbotDTOs;

public class ChatBotUserSuggestedLink
{
    public string Label { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
}

public class ChatBotUserResponse
{
    public string Answer { get; set; } = string.Empty;
    public List<ChatBotUserSuggestedLink> SuggestedLinks { get; set; } = new();
    public List<string> ToolsUsed { get; set; } = new();
}

public class ChatBotUserConfigResponse
{
    public string BotName { get; set; } = string.Empty;
    public string WelcomeMessage { get; set; } = string.Empty;
    public List<string> SuggestedQuestions { get; set; } = new();
    public string Model { get; set; } = string.Empty;
}
