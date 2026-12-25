using System.Globalization;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace EmailClient.Services;

/// <summary>
/// Làm sạch nội dung HTML của thư bằng bộ quét thẻ tuyến tính O(n): chặn script,
/// trình xử lý sự kiện, chú thích có điều kiện, CSS độc hại và tài nguyên mạng bên ngoài;
/// đồng thời giải mã ảnh nội tuyến <c>cid:</c> sang <c>data:</c> URI an toàn.
/// </summary>
/// <remarks>
/// Vì hiển thị HTML bằng control <c>WebBrowser</c> của WinForms (nhân MSHTML cũ),
/// bộ lọc phải phòng thủ cả các kỹ thuật XSS cổ điển của IE như <c>expression(...)</c>,
/// <c>behavior:</c>, chú thích điều kiện <c>&lt;!--[if IE]&gt;</c> và ký tự thoát CSS.
/// </remarks>
internal static partial class HtmlMailSanitizer
{
    /// <summary>Danh sách các kiểu MIME ảnh điểm ảnh được phép nhúng nội tuyến dưới dạng base64.</summary>
    private static readonly HashSet<string> AllowedInlineImageTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/png",
        "image/jpeg",
        "image/jpg",
        "image/gif",
        "image/webp",
        "image/bmp"
    };

    /// <summary>
    /// Các thẻ nguy hiểm hoặc không phù hợp để hiển thị: sẽ xóa bỏ cả thẻ mở, nội dung bên trong lẫn thẻ đóng
    /// (ví dụ <c>&lt;script&gt;...&lt;/script&gt;</c>, <c>&lt;svg&gt;...&lt;/svg&gt;</c>).
    /// </summary>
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

    /// <summary>
    /// Các thẻ bao ngoài chỉ cần gỡ bỏ vỏ thẻ nhưng giữ lại nội dung chữ bên trong
    /// (ví dụ <c>&lt;html&gt;</c>, <c>&lt;body&gt;</c>, <c>&lt;form&gt;</c>).
    /// </summary>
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

    /// <summary>Các thuộc tính trỏ tới tài nguyên bên ngoài (ảnh, frame...); chỉ giữ lại ảnh <c>cid:</c> hoặc <c>data:</c> an toàn.</summary>
    private static readonly HashSet<string> ResourceAttributes = new(StringComparer.OrdinalIgnoreCase)
    {
        "src",
        "srcset",
        "background",
        "poster",
        "codebase",
        "data"
    };

    /// <summary>Các thuộc tính đường dẫn liên kết; chỉ cho phép <c>http://</c>, <c>https://</c>, <c>mailto:</c> và neo <c>#</c>.</summary>
    private static readonly HashSet<string> LinkAttributes = new(StringComparer.OrdinalIgnoreCase)
    {
        "href",
        "action"
    };

    /// <summary>Các thuộc tính có thể thực thi mã, chèn HTML con hoặc thay đổi hành vi trang nên bị loại bỏ hoàn toàn.</summary>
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

    /// <summary>
    /// Kiểm tra kiểu MIME có thuộc danh sách định dạng ảnh nội tuyến an toàn hay không.
    /// </summary>
    /// <param name="mimeType">Chuỗi kiểu MIME cần kiểm tra (ví dụ <c>image/png</c>).</param>
    /// <returns><c>true</c> nếu được phép nhúng; ngược lại là <c>false</c> (ví dụ chặn <c>image/svg+xml</c>).</returns>
    public static bool IsSafeInlineImageType(string? mimeType) =>
        !string.IsNullOrWhiteSpace(mimeType) && AllowedInlineImageTypes.Contains(mimeType.Trim());

    /// <summary>
    /// Chuẩn hóa kiểu MIME ảnh nội tuyến (chủ yếu đổi <c>image/jpg</c> không chuẩn thành <c>image/jpeg</c>).
    /// </summary>
    /// <param name="mimeType">Chuỗi kiểu MIME gốc.</param>
    /// <returns>Kiểu MIME chữ thường chuẩn hóa.</returns>
    public static string NormalizeInlineImageMimeType(string mimeType)
    {
        string normalized = mimeType.Trim().ToLowerInvariant();
        return normalized == "image/jpg" ? "image/jpeg" : normalized;
    }

    /// <summary>
    /// Điểm vào chính: làm sạch đoạn HTML bất kỳ và bọc vào khung tài liệu HTML an toàn có kèm
    /// header bảo mật <c>Content-Security-Policy</c>.
    /// </summary>
    /// <param name="html">Nội dung HTML thô nhận từ máy chủ thư.</param>
    /// <param name="inlineImageDataUris">Từ điển ánh xạ Content-ID sang chuỗi <c>data:image/...;base64,...</c> an toàn (tùy chọn).</param>
    /// <returns>Chuỗi HTML hoàn chỉnh, an toàn để gán vào <c>WebBrowser.DocumentText</c>.</returns>
    public static string Sanitize(string html, IReadOnlyDictionary<string, string>? inlineImageDataUris = null)
    {
        if (string.IsNullOrWhiteSpace(html))
        {
            return WrapInSafeDocument(string.Empty);
        }

        string body = SanitizeFragment(html, inlineImageDataUris);
        return WrapInSafeDocument(body);
    }

    /// <summary>
    /// Quét tuần tự chuỗi HTML từ trái sang phải (mỗi ký tự chỉ duyệt một lần, độ phức tạp O(n))
    /// để lọc bỏ thẻ nguy hiểm, chú thích, CSS độc hại và làm sạch thuộc tính từng thẻ mở.
    /// </summary>
    /// <param name="html">Nội dung HTML thô cần quét.</param>
    /// <param name="inlineImages">Bản đồ ảnh nội tuyến <c>cid:</c> đã giải mã sẵn.</param>
    /// <returns>Phần thân HTML đã được làm sạch.</returns>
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

            // Thẻ nguy hiểm: bỏ cả thẻ mở lẫn toàn bộ nội dung bên trong cho đến thẻ đóng tương ứng.
            if (DroppedContentElements.Contains(tagName))
            {
                index = selfClosing ? afterOpenTag : SkipUntilClosingTag(html, afterOpenTag, tagName);
                continue;
            }

            // Thẻ <style>: tách riêng phần CSS bên trong để làm sạch trước khi xuất lại.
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

            // Thẻ bao ngoài (html, body, form...): chỉ bỏ thẻ mở, tiếp tục duyệt nội dung bên trong.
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

    /// <summary>
    /// Ghi lại một thẻ mở HTML vào bộ đệm đầu ra sau khi đã loại bỏ thuộc tính sự kiện (<c>on*</c>),
    /// thuộc tính bị cấm và làm sạch các giá trị tài nguyên, liên kết, CSS nội tuyến.
    /// </summary>
    /// <param name="output">Bộ đệm <see cref="StringBuilder"/> chứa kết quả HTML sạch.</param>
    /// <param name="tagName">Tên thẻ mở (ví dụ <c>p</c>, <c>img</c>, <c>a</c>).</param>
    /// <param name="attributes">Danh sách thuộc tính đã tách từ thẻ mở.</param>
    /// <param name="selfClosing">Cho biết thẻ có dạng tự đóng (<c>/&gt;</c>) hay không.</param>
    /// <param name="inlineImages">Từ điển ảnh nội tuyến <c>cid:</c> được phép hiển thị.</param>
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
            // Bỏ qua thuộc tính sai cú pháp, trình xử lý sự kiện JS (onclick, onerror...) hoặc thuộc tính nguy hiểm.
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
                // Giải mã HTML entity (ví dụ &#101; -> e) trước khi lọc CSS để tránh lách bộ lọc.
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
                // Giải mã rồi mã hóa lại một lần để chuẩn hóa thực thể HTML và tránh thoát ra khỏi dấu ngoặc kép.
                string decoded = WebUtility.HtmlDecode(attr.Value);
                output.Append(' ').Append(attr.Name).Append("=\"").Append(WebUtility.HtmlEncode(decoded)).Append('"');
            }
        }

        output.Append(selfClosing ? " />" : ">");
    }

    /// <summary>
    /// Kiểm tra và chuyển đổi giá trị của thuộc tính tài nguyên (như <c>src</c>, <c>background</c>):
    /// chặn mọi đường dẫn mạng ngoài, chỉ cho phép ảnh <c>cid:</c> có thật hoặc <c>data:</c> base64 hợp lệ.
    /// </summary>
    /// <param name="rawValue">Giá trị thô đọc từ thuộc tính HTML.</param>
    /// <param name="inlineImages">Bản đồ ánh xạ Content-ID sang data URI an toàn.</param>
    /// <returns>Chuỗi data URI an toàn, hoặc chuỗi rỗng nếu tài nguyên không được phép.</returns>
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

    /// <summary>
    /// Kiểm tra giá trị của thuộc tính liên kết (<c>href</c>, <c>action</c>);
    /// chặn các giao thức thực thi như <c>javascript:</c> hoặc <c>vbscript:</c>.
    /// </summary>
    /// <param name="rawValue">Giá trị thô của liên kết.</param>
    /// <returns>Liên kết gốc nếu dùng giao thức an toàn; ngược lại thay bằng <c>"#"</c>.</returns>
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

    /// <summary>
    /// Xác minh một chuỗi URI có đúng dạng ảnh nhúng base64 an toàn
    /// (<c>data:image/(png|jpeg|gif|webp|bmp);base64,&lt;ký-tự-base64&gt;</c>) hay không.
    /// </summary>
    /// <param name="value">Chuỗi URI cần kiểm tra.</param>
    /// <returns><c>true</c> nếu đúng chuẩn và chỉ chứa ký tự base64 hợp lệ.</returns>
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

        // Chỉ chấp nhận đúng bảng ký tự base64 chuẩn để chặn chèn mã lạ phía sau.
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

    /// <summary>
    /// Làm sạch CSS (cả trong thẻ <c>&lt;style&gt;</c> lẫn thuộc tính <c>style=""</c>) bằng cách
    /// gỡ chú thích/chuỗi thoát rồi lặp lọc tối đa 4 lượt để chặn các chỉ thị nguy hiểm.
    /// </summary>
    /// <param name="css">Chuỗi CSS thô cần lọc.</param>
    /// <returns>Chuỗi CSS đã làm sạch, hoặc chuỗi rỗng nếu vẫn còn dấu hiệu mã độc.</returns>
    private static string SanitizeCss(string css)
    {
        if (string.IsNullOrWhiteSpace(css))
        {
            return string.Empty;
        }

        string normalized = NormalizeCssCommentsAndEscapes(css);
        // Lặp tối đa 4 lượt để xử lý trường hợp kẻ tấn công lồng lệnh này bên trong lệnh khác.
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

            // Dừng sớm nếu một lượt quét không còn thay đổi gì nữa.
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

    /// <summary>
    /// Bỏ chú thích CSS (<c>/* ... */</c>) và giải mã các chuỗi thoát ngược (ví dụ <c>\72 </c> thành <c>r</c>)
    /// để kẻ tấn công không thể che giấu từ khóa độc hại trước khi chạy Regex lọc.
    /// </summary>
    /// <param name="css">Chuỗi CSS gốc.</param>
    /// <returns>Chuỗi CSS đã chuẩn hóa, không còn chú thích hay ký tự <c>&lt;</c>, <c>&gt;</c>, <c>\0</c>.</returns>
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

    /// <summary>
    /// Phân tích danh sách thuộc tính của một thẻ mở từ sau tên thẻ cho tới dấu đóng <c>&gt;</c> hoặc <c>/&gt;</c>.
    /// </summary>
    /// <remarks>
    /// Xử lý được cả thuộc tính ngăn cách bằng dấu gạch chéo (ví dụ <c>&lt;img/onerror=...&gt;</c>),
    /// giá trị trong nháy đơn, nháy kép lẫn không có dấu nháy.
    /// </remarks>
    /// <param name="html">Chuỗi HTML gốc.</param>
    /// <param name="start">Vị trí ký tự ngay sau tên thẻ mở.</param>
    /// <param name="selfClosing">Đầu ra cho biết thẻ có kết thúc bằng <c>/&gt;</c> hay không.</param>
    /// <param name="attributes">Đầu ra danh sách các cặp tên-giá trị thuộc tính đã đọc được.</param>
    /// <returns>Chỉ số của ký tự <c>&gt;</c> đóng thẻ, hoặc <c>-1</c> nếu thẻ chưa được đóng.</returns>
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

    /// <summary>
    /// Bỏ qua toàn bộ nội dung nằm giữa vị trí hiện tại và thẻ đóng tương ứng (ví dụ bỏ hết thân <c>&lt;script&gt;</c>).
    /// </summary>
    /// <param name="html">Chuỗi HTML gốc.</param>
    /// <param name="start">Vị trí bắt đầu ngay sau thẻ mở.</param>
    /// <param name="tagName">Tên thẻ cần tìm thẻ đóng.</param>
    /// <returns>Chỉ số ký tự tiếp theo ngay sau thẻ đóng (hoặc cuối chuỗi nếu không tìm thấy).</returns>
    private static int SkipUntilClosingTag(string html, int start, string tagName) =>
        ExtractUntilClosingTag(html, start, tagName, out _);

    /// <summary>
    /// Đọc trích xuất phần văn bản bên trong thẻ cho tới khi gặp thẻ đóng <c>&lt;/tagName&gt;</c>.
    /// </summary>
    /// <param name="html">Chuỗi HTML gốc.</param>
    /// <param name="start">Vị trí bắt đầu ngay sau thẻ mở.</param>
    /// <param name="tagName">Tên thẻ cần tìm thẻ đóng (không phân biệt hoa/thường).</param>
    /// <param name="innerText">Phần nội dung thô nằm giữa thẻ mở và thẻ đóng.</param>
    /// <returns>Chỉ số ký tự tiếp theo ngay sau thẻ đóng (hoặc cuối chuỗi nếu thiếu thẻ đóng).</returns>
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

    /// <summary>
    /// Tìm vị trí kết thúc của tên thẻ HTML (bắt đầu bằng chữ cái ASCII, theo sau là chữ/số/gạch ngang/hai chấm).
    /// </summary>
    /// <param name="html">Chuỗi HTML gốc.</param>
    /// <param name="start">Vị trí ký tự đầu tiên của tên thẻ.</param>
    /// <returns>Chỉ số ngay sau ký tự cuối cùng của tên thẻ (bằng <paramref name="start"/> nếu không hợp lệ).</returns>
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

    /// <summary>
    /// Kiểm tra tên thuộc tính HTML chỉ chứa các ký tự an toàn và bắt đầu bằng chữ cái ASCII.
    /// </summary>
    /// <param name="name">Tên thuộc tính cần kiểm tra.</param>
    /// <returns><c>true</c> nếu tên thuộc tính hợp lệ.</returns>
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

    /// <summary>
    /// So khớp chính xác chuỗi <paramref name="literal"/> tại vị trí <paramref name="index"/> (có phân biệt hoa/thường)
    /// bằng <c>Span</c> để tránh tạo chuỗi con thừa trên bộ nhớ heap.
    /// </summary>
    /// <param name="text">Chuỗi nguồn cần kiểm tra.</param>
    /// <param name="index">Vị trí bắt đầu so khớp.</param>
    /// <param name="literal">Chuỗi mẫu cần đối chiếu.</param>
    /// <returns><c>true</c> nếu đoạn con khớp hoàn toàn với <paramref name="literal"/>.</returns>
    private static bool MatchesAt(string text, int index, string literal) =>
        index + literal.Length <= text.Length
        && text.AsSpan(index, literal.Length).Equals(literal.AsSpan(), StringComparison.Ordinal);

    /// <summary>
    /// So khớp chuỗi <paramref name="literal"/> tại vị trí <paramref name="index"/> không phân biệt chữ hoa/thường.
    /// </summary>
    /// <param name="text">Chuỗi nguồn cần kiểm tra.</param>
    /// <param name="index">Vị trí bắt đầu so khớp.</param>
    /// <param name="literal">Chuỗi mẫu cần đối chiếu.</param>
    /// <returns><c>true</c> nếu đoạn con khớp không phân biệt hoa/thường.</returns>
    private static bool MatchesIgnoreCaseAt(string text, int index, string literal) =>
        index + literal.Length <= text.Length
        && text.AsSpan(index, literal.Length).Equals(literal.AsSpan(), StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Loại bỏ toàn bộ khoảng trắng và ký tự điều khiển để phát hiện các chiêu lách luật
    /// như <c>java\nscript:</c> hoặc <c>c i d :</c>.
    /// </summary>
    /// <remarks>
    /// Sử dụng <c>stackalloc</c> với chuỗi ngắn (dưới hoặc bằng 512 ký tự) để cấp phát trực tiếp trên stack cho nhanh.
    /// </remarks>
    /// <param name="value">Chuỗi đầu vào cần nén bỏ khoảng trắng và ký tự điều khiển.</param>
    /// <returns>Chuỗi đã loại sạch khoảng trắng và ký tự điều khiển.</returns>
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

    /// <summary>
    /// Chuẩn hóa mã <c>Content-ID</c> (giải mã ký tự phần trăm URL và bỏ cặp ngoặc nhọn <c>&lt;...&gt;</c> hai đầu)
    /// để khóa tra cứu giữa header MIME và thẻ <c>&lt;img src="cid:..."&gt;</c> luôn khớp nhau.
    /// </summary>
    /// <param name="contentId">Chuỗi Content-ID thô.</param>
    /// <returns>Mã Content-ID đã chuẩn hóa.</returns>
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

    /// <summary>
    /// Bọc phần thân HTML đã lọc sạch vào một tài liệu HTML hoàn chỉnh có UTF-8,
    /// chính sách bảo mật <c>Content-Security-Policy</c> (chặn mọi kết nối ngoài, chỉ cho ảnh <c>data:</c>)
    /// và kiểu chữ hiển thị dễ đọc.
    /// </summary>
    /// <param name="sanitizedBody">Nội dung phần thân HTML đã được làm sạch.</param>
    /// <returns>Tài liệu HTML đầy đủ để hiển thị trong cửa sổ đọc thư.</returns>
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

    /// <summary>Cấu trúc gọn nhẹ lưu một cặp tên-giá trị thuộc tính khi quét thẻ HTML.</summary>
    /// <param name="Name">Tên thuộc tính HTML.</param>
    /// <param name="Value">Giá trị thuộc tính (hoặc <c>null</c> nếu là thuộc tính không kèm giá trị).</param>
    private readonly record struct HtmlAttribute(string Name, string? Value);

    /// <summary>Regex biên dịch sẵn để loại bỏ chỉ thị <c>@import</c> dùng tải CSS ngoài.</summary>
    /// <returns>Đối tượng <see cref="Regex"/> khớp chỉ thị <c>@import</c>.</returns>
    [GeneratedRegex(@"@import\b[^;]*;?", RegexOptions.IgnoreCase)]
    private static partial Regex CssImportRegex();

    /// <summary>Regex biên dịch sẵn để chặn biểu thức JS cũ <c>expression(...)</c> của Internet Explorer.</summary>
    /// <returns>Đối tượng <see cref="Regex"/> khớp <c>expression(...)</c>.</returns>
    [GeneratedRegex(@"expression\s*\([^)]*\)", RegexOptions.IgnoreCase)]
    private static partial Regex CssExpressionRegex();

    /// <summary>Regex biên dịch sẵn để chặn thuộc tính <c>behavior:</c> dùng nạp tệp HTC độc hại trong IE.</summary>
    /// <returns>Đối tượng <see cref="Regex"/> khớp <c>behavior:</c>.</returns>
    [GeneratedRegex(@"behavior\s*:[^;]*;?", RegexOptions.IgnoreCase)]
    private static partial Regex CssBehaviorRegex();

    /// <summary>Regex biên dịch sẵn để chặn thuộc tính <c>-moz-binding:</c> cũ của Firefox.</summary>
    /// <returns>Đối tượng <see cref="Regex"/> khớp <c>-moz-binding:</c>.</returns>
    [GeneratedRegex(@"-moz-binding\s*:[^;]*;?", RegexOptions.IgnoreCase)]
    private static partial Regex CssMozBindingRegex();

    /// <summary>Regex biên dịch sẵn để tìm và kiểm duyệt mọi giá trị <c>url(...)</c> trong CSS.</summary>
    /// <returns>Đối tượng <see cref="Regex"/> khớp <c>url(...)</c> và bắt nội dung bên trong ngoặc.</returns>
    [GeneratedRegex(@"url\s*\(([^)]*)\)", RegexOptions.IgnoreCase)]
    private static partial Regex CssUrlRegex();

    /// <summary>Regex kiểm tra chốt chặn cuối: phát hiện mọi dấu hiệu từ khóa nguy hiểm còn sót trong CSS.</summary>
    /// <returns>Đối tượng <see cref="Regex"/> khớp các mẫu CSS/script độc hại còn tồn dư.</returns>
    [GeneratedRegex(@"expression\s*\(|@import\b|behavior\s*:|-moz-binding\s*:|javascript\s*:|vbscript\s*:", RegexOptions.IgnoreCase)]
    private static partial Regex CssDangerousResidualRegex();
}
