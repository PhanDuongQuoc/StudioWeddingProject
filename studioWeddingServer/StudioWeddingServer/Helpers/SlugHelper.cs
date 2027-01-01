using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace StudioWeddingServer.Helpers;

public static class SlugHelper
{
    public static string Generate(string input, string fallbackPrefix = "item")
    {
        if (string.IsNullOrWhiteSpace(input))
            return $"{fallbackPrefix}-{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}";

        var normalized = input.Trim().ToLowerInvariant()
            .Replace('đ', 'd')
            .Normalize(NormalizationForm.FormD);

        var sb = new StringBuilder();
        foreach (var ch in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
            {
                sb.Append(ch);
            }
        }

        var cleaned = Regex.Replace(sb.ToString().Normalize(NormalizationForm.FormC), @"[^a-z0-9]+", "-");
        cleaned = cleaned.Trim('-');
        return string.IsNullOrWhiteSpace(cleaned)
            ? $"{fallbackPrefix}-{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}"
            : cleaned;
    }
}

