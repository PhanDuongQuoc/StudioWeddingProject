using Google.GenAI;
using Google.GenAI.Types;
using StudioWeddingServer.DTOs.AdminPageDTOs;
using StudioWeddingServer.Tools.AdminPage;

namespace StudioWeddingServer.Services.AdminPageServices.AdminChatBotServices;

public class AdminChatBotService : IAdminChatBotService
{
    private const string FallbackModel = "gemini-2.5-flash";
    private const int MaxToolRounds = 5;

    private readonly Client _client;
    private readonly IConfiguration _configuration;
    private readonly AdminChatBotRuleLoader _ruleLoader;
    private readonly AdminChatBotTools _tools;
    private readonly ILogger<AdminChatBotService> _logger;

    public AdminChatBotService(
        Client client,
        IConfiguration configuration,
        AdminChatBotRuleLoader ruleLoader,
        AdminChatBotTools tools,
        ILogger<AdminChatBotService> logger)
    {
        _client = client;
        _configuration = configuration;
        _ruleLoader = ruleLoader;
        _tools = tools;
        _logger = logger;
    }

    public AdminChatBotConfigResponse GetConfig()
    {
        var rules = _ruleLoader.GetRules();
        return new AdminChatBotConfigResponse
        {
            BotName = rules.BotName,
            WelcomeMessage = rules.WelcomeMessage,
            SuggestedQuestions = rules.SuggestedQuestions,
            Model = _configuration["Gemini:Model"] ?? FallbackModel
        };
    }

    public async Task<string> SendMessage(string message, AdminChatBotCallerContext caller)
    {
        var result = await SendMessageAsync(new AdminChatBotRequest { Message = message }, caller);
        return result.Answer;
    }

    public async Task<AdminChatBotResponse> SendMessageAsync(
        AdminChatBotRequest request,
        AdminChatBotCallerContext caller)
    {
        var configuredModel = _configuration["Gemini:Model"]?.Trim();
        var model = string.IsNullOrWhiteSpace(configuredModel) ? FallbackModel : configuredModel;

        var systemInstruction = _ruleLoader.BuildSystemInstruction(caller.DisplayName, caller.Roles);
        var contents = BuildConversationContents(request);

        var config = new GenerateContentConfig
        {
            SystemInstruction = new Content
            {
                Parts = new List<Part> { new Part { Text = systemInstruction } }
            },
            Tools = _tools.GetToolDeclarations(),
            Temperature = 0.25f
        };

        var toolsUsed = new List<string>();
        var suggestedLinks = new List<AdminChatBotSuggestedLink>();
        var actionExecuted = false;

        for (var round = 0; round < MaxToolRounds; round++)
        {
            var response = await CallGeminiWithFallbackAsync(model, contents, config);
            var candidateContent = response.Candidates?.FirstOrDefault()?.Content;
            var parts = candidateContent?.Parts;

            if (parts == null || parts.Count == 0)
            {
                return new AdminChatBotResponse
                {
                    Answer = "Trợ lý AI quản trị hiện chưa nhận được phản hồi. Vui lòng thử lại.",
                    SuggestedLinks = DeduplicateLinks(suggestedLinks),
                    ToolsUsed = toolsUsed,
                    ActionExecuted = actionExecuted
                };
            }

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

                return new AdminChatBotResponse
                {
                    Answer = string.IsNullOrWhiteSpace(answerText)
                        ? "AI không trả về nội dung."
                        : answerText,
                    SuggestedLinks = DeduplicateLinks(suggestedLinks),
                    ToolsUsed = toolsUsed,
                    ActionExecuted = actionExecuted
                };
            }

            contents.Add(new Content
            {
                Role = "model",
                Parts = parts
            });

            var toolResponseParts = new List<Part>();

            foreach (var fc in functionCalls)
            {
                var toolName = fc.Name!;
                toolsUsed.Add(toolName);

                var toolResult = await _tools.ExecuteAsync(toolName, fc.Args, caller);
                suggestedLinks.AddRange(toolResult.SuggestedLinks);
                if (toolResult.MutatedData) actionExecuted = true;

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

        return new AdminChatBotResponse
        {
            Answer = "Đã xử lý xong truy vấn dữ liệu quản trị. Bạn có thể yêu cầu thêm chi tiết hoặc thao tác cụ thể nhé.",
            SuggestedLinks = DeduplicateLinks(suggestedLinks),
            ToolsUsed = toolsUsed,
            ActionExecuted = actionExecuted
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
            _logger.LogWarning(ex, "Model {Model} không khả dụng trên AdminChatBot, tự động chuyển sang {FallbackModel}.", model, FallbackModel);
            return await _client.Models.GenerateContentAsync(
                model: FallbackModel,
                contents: contents,
                config: config
            );
        }
    }

    private static List<Content> BuildConversationContents(AdminChatBotRequest request)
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

    private static List<AdminChatBotSuggestedLink> DeduplicateLinks(List<AdminChatBotSuggestedLink> links)
    {
        return links
            .GroupBy(l => l.Path, StringComparer.OrdinalIgnoreCase)
            .Select(g => g.First())
            .Take(5)
            .ToList();
    }
}
