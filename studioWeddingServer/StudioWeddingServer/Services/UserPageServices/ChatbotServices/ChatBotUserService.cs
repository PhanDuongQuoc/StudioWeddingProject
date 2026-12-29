using Google.GenAI;
using Google.GenAI.Types;
using StudioWeddingServer.DTOs.UserPageDTOs.ChatbotDTOs;
using StudioWeddingServer.Tools.UserPage;

namespace StudioWeddingServer.Services.UserPageServices.ChatbotServices;

public class ChatBotUserService : IChatBotUserService
{
    private const string FallbackModel = "gemini-2.5-flash";
    private const int MaxToolRounds = 4;

    private readonly Client _client;
    private readonly IConfiguration _configuration;
    private readonly ChatBotUserRuleLoader _ruleLoader;
    private readonly ChatBotUserTools _tools;
    private readonly ILogger<ChatBotUserService> _logger;

    public ChatBotUserService(
        Client client,
        IConfiguration configuration,
        ChatBotUserRuleLoader ruleLoader,
        ChatBotUserTools tools,
        ILogger<ChatBotUserService> logger)
    {
        _client = client;
        _configuration = configuration;
        _ruleLoader = ruleLoader;
        _tools = tools;
        _logger = logger;
    }

    public ChatBotUserConfigResponse GetConfig()
    {
        var rules = _ruleLoader.GetRules();
        return new ChatBotUserConfigResponse
        {
            BotName = rules.BotName,
            WelcomeMessage = rules.WelcomeMessage,
            SuggestedQuestions = rules.SuggestedQuestions,
            Model = _configuration["Gemini:Model"] ?? FallbackModel
        };
    }

    public async Task<string> SendMessage(string message)
    {
        var result = await SendMessageAsync(new ChatBotUserRequest { Message = message });
        return result.Answer;
    }

    public async Task<ChatBotUserResponse> SendMessageAsync(ChatBotUserRequest request)
    {
        var configuredModel = _configuration["Gemini:Model"]?.Trim();
        var model = string.IsNullOrWhiteSpace(configuredModel) ? FallbackModel : configuredModel;

        var systemInstruction = _ruleLoader.BuildSystemInstruction();
        var contents = BuildConversationContents(request);

        var config = new GenerateContentConfig
        {
            SystemInstruction = new Content
            {
                Parts = new List<Part> { new Part { Text = systemInstruction } }
            },
            Tools = _tools.GetToolDeclarations(),
            Temperature = 0.4f
        };

        var toolsUsed = new List<string>();
        var suggestedLinks = new List<ChatBotUserSuggestedLink>();

        for (var round = 0; round < MaxToolRounds; round++)
        {
            var response = await CallGeminiWithFallbackAsync(model, contents, config);
            var candidateContent = response.Candidates?.FirstOrDefault()?.Content;
            var parts = candidateContent?.Parts;

            if (parts == null || parts.Count == 0)
            {
                return new ChatBotUserResponse
                {
                    Answer = "Xin lỗi, hiện tại trợ lý AI chưa thể phản hồi. Bạn vui lòng thử lại sau ít phút nhé.",
                    SuggestedLinks = DeduplicateLinks(suggestedLinks),
                    ToolsUsed = toolsUsed
                };
            }

            // Kiểm tra xem Gemini có yêu cầu gọi Tool không
            var functionCalls = parts
                .Where(p => p.FunctionCall != null && !string.IsNullOrWhiteSpace(p.FunctionCall.Name))
                .Select(p => p.FunctionCall!)
                .ToList();

            if (functionCalls.Count == 0)
            {
                var answerText = string.Join(
                    "\n",
                    parts.Where(p => !string.IsNullOrWhiteSpace(p.Text)).Select(p => p.Text!.Trim())
                );

                return new ChatBotUserResponse
                {
                    Answer = string.IsNullOrWhiteSpace(answerText)
                        ? "AI không trả về nội dung."
                        : answerText,
                    SuggestedLinks = DeduplicateLinks(suggestedLinks),
                    ToolsUsed = toolsUsed
                };
            }

            // Thêm lượt model gọi tool vào lịch sử hội thoại
            contents.Add(new Content
            {
                Role = "model",
                Parts = parts
            });

            // Thực thi từng tool với PostgreSQL và gửi kết quả lại cho Gemini
            var toolResponseParts = new List<Part>();

            foreach (var fc in functionCalls)
            {
                var toolName = fc.Name!;
                toolsUsed.Add(toolName);

                var toolResult = await _tools.ExecuteAsync(toolName, fc.Args);
                suggestedLinks.AddRange(toolResult.SuggestedLinks);

                toolResponseParts.Add(new Part
                {
                    FunctionResponse = new FunctionResponse
                    {
                        Id = fc.Id,
                        Name = toolName,
                        Response = toolResult.Payload
                    }
                });
            }

            contents.Add(new Content
            {
                Role = "user",
                Parts = toolResponseParts
            });
        }

        return new ChatBotUserResponse
        {
            Answer = "Mình đã tra cứu xong dữ liệu cho bạn. Bạn có thể hỏi cụ thể hơn về gói cưới, dịch vụ hoặc ngày chụp mong muốn nhé!",
            SuggestedLinks = DeduplicateLinks(suggestedLinks),
            ToolsUsed = toolsUsed
        };
    }

    private async Task<GenerateContentResponse> CallGeminiWithFallbackAsync(
        string model,
        List<Content> contents,
        GenerateContentConfig config)
    {
        try
        {
            return await _client.Models.GenerateContentAsync(
                model: model,
                contents: contents,
                config: config
            );
        }
        catch (Exception ex) when (!string.Equals(model, FallbackModel, StringComparison.OrdinalIgnoreCase) &&
                                   (ex.Message.Contains("404", StringComparison.OrdinalIgnoreCase) ||
                                    ex.Message.Contains("NOT_FOUND", StringComparison.OrdinalIgnoreCase) ||
                                    ex.Message.Contains("not found", StringComparison.OrdinalIgnoreCase)))
        {
            _logger.LogWarning(ex, "Model {Model} không khả dụng, tự động chuyển sang {FallbackModel}.", model, FallbackModel);
            return await _client.Models.GenerateContentAsync(
                model: FallbackModel,
                contents: contents,
                config: config
            );
        }
    }

    private static List<Content> BuildConversationContents(ChatBotUserRequest request)
    {
        var contents = new List<Content>();

        if (request.History != null)
        {
            foreach (var item in request.History.TakeLast(12))
            {
                if (string.IsNullOrWhiteSpace(item.Text)) continue;
                var role = string.Equals(item.Role, "model", StringComparison.OrdinalIgnoreCase)
                    ? "model"
                    : "user";

                contents.Add(new Content
                {
                    Role = role,
                    Parts = new List<Part> { new Part { Text = item.Text.Trim() } }
                });
            }
        }

        contents.Add(new Content
        {
            Role = "user",
            Parts = new List<Part> { new Part { Text = request.Message.Trim() } }
        });

        return contents;
    }

    private static List<ChatBotUserSuggestedLink> DeduplicateLinks(List<ChatBotUserSuggestedLink> links)
    {
        return links
            .GroupBy(l => l.Path, StringComparer.OrdinalIgnoreCase)
            .Select(g => g.First())
            .Take(5)
            .ToList();
    }
}
