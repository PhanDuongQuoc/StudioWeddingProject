using System.Text;

namespace StudioWeddingServer.Services.UserPageServices.ChatbotServices;

public class ChatBotUserRulesModel
{
    public string BotName { get; set; } = "Trợ lý Hỷ Sự Studio";
    public string Role { get; set; } = string.Empty;
    public string Language { get; set; } = "Tiếng Việt";
    public string Tone { get; set; } = string.Empty;
    public string WelcomeMessage { get; set; } = string.Empty;
    public Dictionary<string, string> StudioInfo { get; set; } = new();
    public List<string> HardRules { get; set; } = new();
    public List<string> OutOfScopePolicy { get; set; } = new();
    public List<string> SuggestedQuestions { get; set; } = new();
}

/// <summary>
/// Đọc file quy luật YAML (Configurations/UserPage/chatbot-user.yml)
/// Hỗ trợ hot-reload tự động mỗi khi file YAML thay đổi.
/// </summary>
public class ChatBotUserRuleLoader
{
    private readonly string _yamlPath;
    private readonly object _lock = new();
    private DateTime _lastWriteUtc = DateTime.MinValue;
    private ChatBotUserRulesModel _cachedRules = new();

    public ChatBotUserRuleLoader(IWebHostEnvironment env)
    {
        var contentPath = Path.Combine(env.ContentRootPath, "Configurations", "UserPage", "chatbot-user.yml");
        var basePath = Path.Combine(AppContext.BaseDirectory, "Configurations", "UserPage", "chatbot-user.yml");
        _yamlPath = File.Exists(contentPath) ? contentPath : basePath;
    }

    public ChatBotUserRulesModel GetRules()
    {
        lock (_lock)
        {
            if (!File.Exists(_yamlPath))
                return _cachedRules;

            var writeTime = File.GetLastWriteTimeUtc(_yamlPath);
            if (writeTime != _lastWriteUtc)
            {
                _cachedRules = ParseYaml(File.ReadAllLines(_yamlPath, Encoding.UTF8));
                _lastWriteUtc = writeTime;
            }

            return _cachedRules;
        }
    }

    public string BuildSystemInstruction()
    {
        var rules = GetRules();
        var sb = new StringBuilder();

        sb.AppendLine($"Bạn là {rules.BotName}.");
        if (!string.IsNullOrWhiteSpace(rules.Role))
            sb.AppendLine($"Vai trò: {rules.Role}");
        if (!string.IsNullOrWhiteSpace(rules.Language))
            sb.AppendLine($"Ngôn ngữ: {rules.Language}");
        if (!string.IsNullOrWhiteSpace(rules.Tone))
            sb.AppendLine($"Giọng điệu: {rules.Tone}");
        sb.AppendLine($"Hôm nay là ngày: {DateTime.Now:yyyy-MM-dd} (múi giờ Việt Nam).");
        sb.AppendLine();

        if (rules.StudioInfo.Count > 0)
        {
            sb.AppendLine("=== THÔNG TIN STUDIO ===");
            foreach (var kv in rules.StudioInfo)
                sb.AppendLine($"- {kv.Key}: {kv.Value}");
            sb.AppendLine();
        }

        if (rules.HardRules.Count > 0)
        {
            sb.AppendLine("=== QUY LUẬT BẮT BUỘC ===");
            foreach (var r in rules.HardRules)
                sb.AppendLine($"- {r}");
            sb.AppendLine();
        }

        if (rules.OutOfScopePolicy.Count > 0)
        {
            sb.AppendLine("=== PHẠM VI HỖ TRỢ ===");
            foreach (var p in rules.OutOfScopePolicy)
                sb.AppendLine($"- {p}");
        }

        return sb.ToString().Trim();
    }

    private static ChatBotUserRulesModel ParseYaml(string[] lines)
    {
        var model = new ChatBotUserRulesModel();
        string currentSection = string.Empty;

        foreach (var rawLine in lines)
        {
            if (string.IsNullOrWhiteSpace(rawLine)) continue;
            var trimmed = rawLine.Trim();
            if (trimmed.StartsWith('#')) continue;

            // Section cấp 1 (không thụt đầu dòng)
            if (!char.IsWhiteSpace(rawLine[0]) && trimmed.EndsWith(':'))
            {
                currentSection = trimmed[..^1].Trim().ToLowerInvariant();
                continue;
            }

            // Danh sách dạng "- item"
            if (trimmed.StartsWith("- "))
            {
                var item = Unquote(trimmed[2..].Trim());
                switch (currentSection)
                {
                    case "hard_rules":
                        model.HardRules.Add(item);
                        break;
                    case "out_of_scope_policy":
                        model.OutOfScopePolicy.Add(item);
                        break;
                    case "suggested_questions":
                        model.SuggestedQuestions.Add(item);
                        break;
                }
                continue;
            }

            // Key: Value trong section
            var colonIdx = trimmed.IndexOf(':');
            if (colonIdx <= 0) continue;

            var key = trimmed[..colonIdx].Trim().ToLowerInvariant();
            var value = Unquote(trimmed[(colonIdx + 1)..].Trim());

            if (currentSection == "bot")
            {
                switch (key)
                {
                    case "name": model.BotName = value; break;
                    case "role": model.Role = value; break;
                    case "language": model.Language = value; break;
                    case "tone": model.Tone = value; break;
                    case "welcome_message": model.WelcomeMessage = value; break;
                }
            }
            else if (currentSection == "studio_info")
            {
                model.StudioInfo[key] = value;
            }
        }

        return model;
    }

    private static string Unquote(string value)
    {
        if (value.Length >= 2 &&
            ((value.StartsWith('"') && value.EndsWith('"')) ||
             (value.StartsWith('\'') && value.EndsWith('\''))))
        {
            return value[1..^1];
        }
        return value;
    }
}
