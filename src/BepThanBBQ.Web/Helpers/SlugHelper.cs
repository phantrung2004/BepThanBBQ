using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace BepThanBBQ.Web.Helpers;

/// <summary>
/// Tiện ích chuyển đổi chuỗi tiếng Việt thành slug thân thiện URL.
/// </summary>
public static partial class SlugHelper
{
    [GeneratedRegex(@"[^a-z0-9\s-]")]
    private static partial Regex InvalidCharsRegex();

    [GeneratedRegex(@"[\s-]+")]
    private static partial Regex WhitespaceOrHyphenRegex();

    public static string ToSlug(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return string.Empty;
        }

        var normalized = input.Trim()
            .Replace('đ', 'd')
            .Replace('Đ', 'D')
            .Normalize(NormalizationForm.FormD);

        var sb = new StringBuilder(normalized.Length);
        foreach (var ch in normalized)
        {
            var category = CharUnicodeInfo.GetUnicodeCategory(ch);
            if (category != UnicodeCategory.NonSpacingMark)
            {
                sb.Append(ch);
            }
        }

        var ascii = sb.ToString()
            .Normalize(NormalizationForm.FormC)
            .ToLowerInvariant();

        ascii = InvalidCharsRegex().Replace(ascii, " ");
        ascii = WhitespaceOrHyphenRegex().Replace(ascii, "-").Trim('-');

        return ascii;
    }
}
