using System.Globalization;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace EmailClient.Services;

/// <summary>
/// Làm sạch nội dung HTML của thư bằng bộ quét thẻ tuyến tính O(n): chặn script,
/// trình xử lý sự kiện, chú thích có điều kiện, CSS độc hại và tài nguyên mạng bên ngoài;
/// đồng thời giải mã ảnh nội tuyến cid: sang data URI an toàn.
/// </summary>
internal static partial class HtmlMailSanitizer
{
    private static readonly HashSet<string> AllowedInlineImageTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/png",
        "image/jpeg",
        "image/jpg",
        "image/gif",
        "image/webp",
        "image/bmp"
    };

    private static readonly HashSet<string> DroppedContentElements = new(StringComparer.OrdinalIgnoreCase)
    {
        "script",
        "iframe",
        "object",
        "applet",
        "embed",
        "svg",
        "math",
        "noscript",
        "head",
        "title",
        "textarea",
        "xmp",
        "template",
        "noembed",
        "noframes"
    };

    private static readonly HashSet<string> StrippedWrapperElements = new(StringComparer.OrdinalIgnoreCase)
    {
        "html",
        "body",
        "form",
        "base",
        "link",
        "meta",
        "frame",
        "frameset",
        "marquee",
        "blink"
    };

    private static readonly HashSet<string> ResourceAttributes = new(StringComparer.OrdinalIgnoreCase)
    {
        "src",
        "srcset",
        "background",
        "poster",
        "codebase",
        "data"
    };

    private static readonly HashSet<string> LinkAttributes = new(StringComparer.OrdinalIgnoreCase)
    {
        "href",
        "action"
    };

    private static readonly HashSet<string> BlockedAttributes = new(StringComparer.OrdinalIgnoreCase)
    {
        "srcdoc",
        "formaction",
        "xlink:href",
        "dynsrc",
        "lowsrc",
        "ping",
        "xmlns",
        "http-equiv"
    };

    public static bool IsSafeInlineImageType(string? mimeType) =>
        !string.IsNullOrWhiteSpace(mimeType) && AllowedInlineImageTypes.Contains(mimeType.Trim());

    public static string NormalizeInlineImageMimeType(string mimeType)
    {
        string normalized = mimeType.Trim().ToLowerInvariant();
        return normalized == "image/jpg" ? "image/jpeg" : normalized;
    }

    public static string Sanitize(string html, IReadOnlyDictionary<string, string>? inlineImageDataUris = null)
    {
        if (string.IsNullOrWhiteSpace(html))
        {
            return WrapInSafeDocument(string.Empty);
        }

        string body = SanitizeFragment(html, inlineImageDataUris);
        return WrapInSafeDocument(body);
    }

    private static string SanitizeFragment(string html, IReadOnlyDictionary<string, string>? inlineImages)
    {
        var output = new StringBuilder(html.Length);
        int index = 0;
        int length = html.Length;

        while (index < length)
        {
            int tagStart = html.IndexOf('<', index);
            if (tagStart < 0)
            {
                output.Append(html, index, length - index);
                break;
            }

            if (tagStart > index)
            {
                output.Append(html, index, tagStart - index);
            }

            // Chú thích HTML (bao gồm chú thích có điều kiện của IE/MSHTML)
            if (MatchesAt(html, tagStart, "<!--"))
            {
                int commentEnd = html.IndexOf("-->", tagStart + 4, StringComparison.Ordinal);
                index = commentEnd >= 0 ? commentEnd + 3 : length;
                continue;
            }

            // Khai báo <!DOCTYPE ...> hoặc processing instruction <?...?>
            if (tagStart + 1 < length && (html[tagStart + 1] == '!' || html[tagStart + 1] == '?'))
            {
                int declEnd = html.IndexOf('>', tagStart + 2);
                index = declEnd >= 0 ? declEnd + 1 : length;
                continue;
            }

            // Thẻ đóng </name>
            if (tagStart + 1 < length && html[tagStart + 1] == '/')
            {
                int nameStart = tagStart + 2;
                int nameEnd = ScanTagNameEnd(html, nameStart);
                if (nameEnd > nameStart)
                {
                    int closeEnd = html.IndexOf('>', nameEnd);
                    if (closeEnd >= 0)
                    {
                        string closingName = html[nameStart..nameEnd];
                        if (!DroppedContentElements.Contains(closingName)
                            && !StrippedWrapperElements.Contains(closingName)
                            && !closingName.Equals("style", StringComparison.OrdinalIgnoreCase))
                        {
                            output.Append("</").Append(closingName).Append('>');
                        }

                        index = closeEnd + 1;
                        continue;
                    }
                }

                output.Append("&lt;");
                index = tagStart + 1;
                continue;
            }

            // Thẻ mở <name ...>
            int openNameStart = tagStart + 1;
            int openNameEnd = ScanTagNameEnd(html, openNameStart);
            if (openNameEnd == openNameStart
                || openNameEnd >= length
                || (!char.IsWhiteSpace(html[openNameEnd]) && html[openNameEnd] != '/' && html[openNameEnd] != '>'))
            {
                // Không phải thẻ HTML hợp lệ (ví dụ `<sc<script>` hoặc `a < b`) → mã hóa `<` để tránh ghép thẻ.
                output.Append("&lt;");
                index = tagStart + 1;
                continue;
            }

            string tagName = html[openNameStart..openNameEnd];
            int tagEnd = FindTagClose(html, openNameEnd, out bool selfClosing, out var attributes);
            if (tagEnd < 0)
            {
                // Thẻ không đóng dấu `>`: bỏ qua nếu là thẻ nguy hiểm, ngược lại mã hóa `<`.
                if (DroppedContentElements.Contains(tagName) || StrippedWrapperElements.Contains(tagName))
                {
                    break;
                }

                output.Append("&lt;");
                index = tagStart + 1;
                continue;
            }

            int afterOpenTag = tagEnd + 1;

            if (DroppedContentElements.Contains(tagName))
            {
                index = selfClosing ? afterOpenTag : SkipUntilClosingTag(html, afterOpenTag, tagName);
                continue;
            }

            if (tagName.Equals("style", StringComparison.OrdinalIgnoreCase))
            {
                if (selfClosing)
                {
                    index = afterOpenTag;
                    continue;
                }

                int nextIndex = ExtractUntilClosingTag(html, afterOpenTag, "style", out string rawCss);
                string safeCss = SanitizeCss(rawCss);
                if (!string.IsNullOrWhiteSpace(safeCss))
                {
                    output.Append("<style>").Append(safeCss).Append("</style>");
                }

                index = nextIndex;
                continue;
            }

            if (StrippedWrapperElements.Contains(tagName))
            {
                index = afterOpenTag;
                continue;
            }

            EmitSanitizedOpeningTag(output, tagName, attributes, selfClosing, inlineImages);
            index = afterOpenTag;
        }

        return output.ToString();
    }

    private static void EmitSanitizedOpeningTag(
        StringBuilder output,
        string tagName,
        List<HtmlAttribute> attributes,
        bool selfClosing,
        IReadOnlyDictionary<string, string>? inlineImages)
    {
        output.Append('<').Append(tagName);

        foreach (var attr in attributes)
        {
            if (!IsValidAttributeName(attr.Name)
                || attr.Name.StartsWith("on", StringComparison.OrdinalIgnoreCase)
                || BlockedAttributes.Contains(attr.Name))
            {
                continue;
            }

            if (ResourceAttributes.Contains(attr.Name))
            {
                string safeResource = SanitizeResourceValue(attr.Value ?? string.Empty, inlineImages);
                output.Append(' ').Append(attr.Name).Append("=\"").Append(WebUtility.HtmlEncode(safeResource)).Append('"');
                continue;
            }

            if (LinkAttributes.Contains(attr.Name))
            {
                string safeLink = SanitizeLinkValue(attr.Value ?? string.Empty);
                output.Append(' ').Append(attr.Name).Append("=\"").Append(WebUtility.HtmlEncode(safeLink)).Append('"');
                continue;
            }

            if (attr.Name.Equals("style", StringComparison.OrdinalIgnoreCase))
            {
                string decodedStyle = WebUtility.HtmlDecode(attr.Value ?? string.Empty);
                string safeStyle = SanitizeCss(decodedStyle);
                if (!string.IsNullOrWhiteSpace(safeStyle))
                {
                    output.Append(" style=\"").Append(WebUtility.HtmlEncode(safeStyle)).Append('"');
                }
                continue;
            }

            if (attr.Value is null)
            {
                output.Append(' ').Append(attr.Name);
            }
            else
            {
                string decoded = WebUtility.HtmlDecode(attr.Value);
                output.Append(' ').Append(attr.Name).Append("=\"").Append(WebUtility.HtmlEncode(decoded)).Append('"');
            }
        }

        output.Append(selfClosing ? " />" : ">");
    }

    private static string SanitizeResourceValue(string rawValue, IReadOnlyDictionary<string, string>? inlineImages)
    {
        string decoded = WebUtility.HtmlDecode(rawValue).Trim();
        if (decoded.Length == 0)
        {
            return string.Empty;
        }

        string compact = StripWhitespaceAndControl(decoded);
        if (compact.StartsWith("cid:", StringComparison.OrdinalIgnoreCase))
        {
            string rawCid = decoded.Trim();
            int colon = rawCid.IndexOf(':');
            string cid = colon >= 0 ? NormalizeContentId(rawCid[(colon + 1)..]) : string.Empty;
            if (cid.Length > 0
                && inlineImages is not null
                && inlineImages.TryGetValue(cid, out string? dataUri)
                && IsSafeDataImageUri(dataUri))
            {
                return dataUri;
            }

            return string.Empty;
        }

        return IsSafeDataImageUri(compact) ? compact : string.Empty;
    }

    private static string SanitizeLinkValue(string rawValue)
    {
        string decoded = WebUtility.HtmlDecode(rawValue).Trim();
        if (decoded.Length == 0)
        {
            return "#";
        }

        string compact = StripWhitespaceAndControl(decoded);
        if (compact.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
            || compact.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
            || compact.StartsWith("mailto:", StringComparison.OrdinalIgnoreCase)
            || compact.StartsWith('#'))
        {
            return decoded;
        }

        return "#";
    }

    private static bool IsSafeDataImageUri(string value)
    {
        string compact = StripWhitespaceAndControl(value);
        if (!compact.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        int base64Marker = compact.IndexOf(";base64,", 5, StringComparison.OrdinalIgnoreCase);
        if (base64Marker < 0)
        {
            return false;
        }

        string mimeType = compact[5..base64Marker];
        if (!IsSafeInlineImageType(mimeType))
        {
            return false;
        }

        ReadOnlySpan<char> payload = compact.AsSpan(base64Marker + 8);
        if (payload.IsEmpty)
        {
            return false;
        }

        foreach (char ch in payload)
        {
            bool isBase64Char = (ch >= 'A' && ch <= 'Z')
                || (ch >= 'a' && ch <= 'z')
                || (ch >= '0' && ch <= '9')
                || ch is '+' or '/' or '=';
            if (!isBase64Char)
            {
                return false;
            }
        }

        return true;
    }

    private static string SanitizeCss(string css)
    {
        if (string.IsNullOrWhiteSpace(css))
        {
            return string.Empty;
        }

        string normalized = NormalizeCssCommentsAndEscapes(css);
        for (int pass = 0; pass < 4; pass++)
        {
            string previous = normalized;
            // Thay bằng khoảng trắng thay vì chuỗi rỗng để tránh ghép nối ký tự hai bên thành lệnh độc hại mới.
            normalized = CssImportRegex().Replace(normalized, " ");
            normalized = CssExpressionRegex().Replace(normalized, "none");
            normalized = CssBehaviorRegex().Replace(normalized, " ");
            normalized = CssMozBindingRegex().Replace(normalized, " ");
            normalized = CssUrlRegex().Replace(normalized, match =>
            {
                string rawUrl = match.Groups[1].Value.Trim().Trim('"', '\'');
                return IsSafeDataImageUri(rawUrl) ? $"url({StripWhitespaceAndControl(rawUrl)})" : "none";
            });

            if (string.Equals(normalized, previous, StringComparison.Ordinal))
            {
                break;
            }
        }

        // Chặn mọi lệnh nguy hiểm còn sót (kể cả khi chèn khoảng trắng trước dấu mở ngoặc).
        if (CssDangerousResidualRegex().IsMatch(normalized))
        {
            return string.Empty;
        }

        return normalized.Trim();
    }

    private static string NormalizeCssCommentsAndEscapes(string css)
    {
        var sb = new StringBuilder(css.Length);
        int i = 0;
        int len = css.Length;

        while (i < len)
        {
            // Bỏ chú thích CSS /* ... */
            if (css[i] == '/' && i + 1 < len && css[i + 1] == '*')
            {
                int end = css.IndexOf("*/", i + 2, StringComparison.Ordinal);
                i = end >= 0 ? end + 2 : len;
                continue;
            }

            // Giải mã chuỗi escape ngược `\` trong CSS (ví dụ `\72 ` → `r`) để không qua mặt bộ lọc.
            if (css[i] == '\\')
            {
                i++;
                if (i >= len)
                {
                    break;
                }

                if (css[i] is '\r' or '\n' or '\f')
                {
                    if (css[i] == '\r' && i + 1 < len && css[i + 1] == '\n')
                    {
                        i++;
                    }

                    i++;
                    continue;
                }

                int hexStart = i;
                while (i < len && i - hexStart < 6 && Uri.IsHexDigit(css[i]))
                {
                    i++;
                }

                if (i > hexStart)
                {
                    if (int.TryParse(css.AsSpan(hexStart, i - hexStart), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int codePoint)
                        && codePoint > 0 && codePoint <= 0x10FFFF && !char.IsSurrogate((char)Math.Min(codePoint, 0xFFFF)))
                    {
                        string decoded = char.ConvertFromUtf32(codePoint);
                        if (decoded is not "<" and not ">")
                        {
                            sb.Append(decoded);
                        }
                    }

                    // Theo đặc tả CSS, một ký tự trắng sau escape hex được bỏ qua.
                    if (i < len && char.IsWhiteSpace(css[i]))
                    {
                        if (css[i] == '\r' && i + 1 < len && css[i + 1] == '\n')
                        {
                            i++;
                        }

                        i++;
                    }

                    continue;
                }

                char escaped = css[i++];
                if (escaped is not '<' and not '>')
                {
                    sb.Append(escaped);
                }
                continue;
            }

            char ch = css[i++];
            if (ch is not '<' and not '>' and not '\0')
            {
                sb.Append(ch);
            }
        }

        return sb.ToString();
    }

    private static int FindTagClose(string html, int start, out bool selfClosing, out List<HtmlAttribute> attributes)
    {
        attributes = [];
        selfClosing = false;
        int i = start;
        int len = html.Length;

        while (i < len)
        {
            while (i < len && (char.IsWhiteSpace(html[i]) || html[i] == '/'))
            {
                if (html[i] == '/' && i + 1 < len && html[i + 1] == '>')
                {
                    selfClosing = true;
                    return i + 1;
                }

                i++;
            }

            if (i >= len)
            {
                return -1;
            }

            if (html[i] == '>')
            {
                return i;
            }

            int nameStart = i;
            while (i < len && !char.IsWhiteSpace(html[i]) && html[i] != '=' && html[i] != '>' && html[i] != '/')
            {
                i++;
            }

            if (i == nameStart)
            {
                i++;
                continue;
            }

            string attrName = html[nameStart..i];

            while (i < len && char.IsWhiteSpace(html[i]))
            {
                i++;
            }

            string? attrValue = null;
            if (i < len && html[i] == '=')
            {
                i++;
                while (i < len && char.IsWhiteSpace(html[i]))
                {
                    i++;
                }

                if (i < len && (html[i] == '"' || html[i] == '\''))
                {
                    char quote = html[i++];
                    int valStart = i;
                    int quoteEnd = html.IndexOf(quote, valStart);
                    if (quoteEnd >= 0)
                    {
                        attrValue = html[valStart..quoteEnd];
                        i = quoteEnd + 1;
                    }
                    else
                    {
                        attrValue = html[valStart..];
                        i = len;
                    }
                }
                else
                {
                    int valStart = i;
                    while (i < len && !char.IsWhiteSpace(html[i]) && html[i] != '>')
                    {
                        if (html[i] == '/' && i + 1 < len && html[i + 1] == '>')
                        {
                            break;
                        }

                        i++;
                    }

                    attrValue = html[valStart..i];
                }
            }

            attributes.Add(new HtmlAttribute(attrName, attrValue));
        }

        return -1;
    }

    private static int SkipUntilClosingTag(string html, int start, string tagName) =>
        ExtractUntilClosingTag(html, start, tagName, out _);

    private static int ExtractUntilClosingTag(string html, int start, string tagName, out string innerText)
    {
        int i = start;
        int len = html.Length;

        while (i < len)
        {
            int nextClose = html.IndexOf("</", i, StringComparison.Ordinal);
            if (nextClose < 0)
            {
                innerText = html[start..];
                return len;
            }

            int nameStart = nextClose + 2;
            if (MatchesIgnoreCaseAt(html, nameStart, tagName))
            {
                int afterName = nameStart + tagName.Length;
                if (afterName < len && (char.IsWhiteSpace(html[afterName]) || html[afterName] == '>'))
                {
                    int endBracket = html.IndexOf('>', afterName);
                    innerText = html[start..nextClose];
                    return endBracket >= 0 ? endBracket + 1 : len;
                }
            }

            i = nextClose + 2;
        }

        innerText = html[start..];
        return len;
    }

    private static int ScanTagNameEnd(string html, int start)
    {
        if (start >= html.Length || !char.IsAsciiLetter(html[start]))
        {
            return start;
        }

        int i = start + 1;
        while (i < html.Length && (char.IsAsciiLetterOrDigit(html[i]) || html[i] is '-' or ':'))
        {
            i++;
        }

        return i;
    }

    private static bool IsValidAttributeName(string name)
    {
        if (name.Length == 0 || !char.IsAsciiLetter(name[0]))
        {
            return false;
        }

        foreach (char ch in name)
        {
            if (!char.IsAsciiLetterOrDigit(ch) && ch is not ('-' or '_' or ':'))
            {
                return false;
            }
        }

        return true;
    }

    private static bool MatchesAt(string text, int index, string literal) =>
        index + literal.Length <= text.Length
        && text.AsSpan(index, literal.Length).Equals(literal.AsSpan(), StringComparison.Ordinal);

    private static bool MatchesIgnoreCaseAt(string text, int index, string literal) =>
        index + literal.Length <= text.Length
        && text.AsSpan(index, literal.Length).Equals(literal.AsSpan(), StringComparison.OrdinalIgnoreCase);

    private static string StripWhitespaceAndControl(string value)
    {
        Span<char> buffer = value.Length <= 512 ? stackalloc char[value.Length] : new char[value.Length];
        int length = 0;
        foreach (char ch in value)
        {
            if (!char.IsWhiteSpace(ch) && !char.IsControl(ch))
            {
                buffer[length++] = ch;
            }
        }

        return new string(buffer[..length]);
    }

    internal static string NormalizeContentId(string contentId)
    {
        string trimmed = contentId.Trim();
        try
        {
            trimmed = Uri.UnescapeDataString(trimmed);
        }
        catch (UriFormatException)
        {
            // Giữ nguyên giá trị thô nếu Content-ID chứa chuỗi phần trăm không hợp lệ.
        }

        return trimmed.Trim('<', '>').Trim();
    }

    private static string WrapInSafeDocument(string sanitizedBody) => $$"""
        <!DOCTYPE html>
        <html>
        <head>
            <meta charset="utf-8" />
            <meta http-equiv="X-UA-Compatible" content="IE=edge" />
            <meta http-equiv="Content-Security-Policy" content="default-src 'none'; img-src data:; style-src 'unsafe-inline';" />
            <style>
                body {
                    font-family: 'Segoe UI', Arial, sans-serif;
                    font-size: 14px;
                    line-height: 1.6;
                    color: #1e1b4b;
                    background-color: #ffffff;
                    margin: 12px;
                    word-wrap: break-word;
                }
                img {
                    max-width: 100%;
                    height: auto;
                }
                pre, code {
                    white-space: pre-wrap;
                    word-break: break-word;
                }
            </style>
        </head>
        <body>{{sanitizedBody}}</body>
        </html>
        """;

    private readonly record struct HtmlAttribute(string Name, string? Value);

    [GeneratedRegex(@"@import\b[^;]*;?", RegexOptions.IgnoreCase)]
    private static partial Regex CssImportRegex();

    [GeneratedRegex(@"expression\s*\([^)]*\)", RegexOptions.IgnoreCase)]
    private static partial Regex CssExpressionRegex();

    [GeneratedRegex(@"behavior\s*:[^;]*;?", RegexOptions.IgnoreCase)]
    private static partial Regex CssBehaviorRegex();

    [GeneratedRegex(@"-moz-binding\s*:[^;]*;?", RegexOptions.IgnoreCase)]
    private static partial Regex CssMozBindingRegex();

    [GeneratedRegex(@"url\s*\(([^)]*)\)", RegexOptions.IgnoreCase)]
    private static partial Regex CssUrlRegex();

    [GeneratedRegex(@"expression\s*\(|@import\b|behavior\s*:|-moz-binding\s*:|javascript\s*:|vbscript\s*:", RegexOptions.IgnoreCase)]
    private static partial Regex CssDangerousResidualRegex();
}
