using EmailClient.Services;

namespace EmailClient.Tests;

/// <summary>
/// Kiểm thử bảo mật cho <see cref="HtmlMailSanitizer"/>: chặn thẻ nguy hiểm, thuộc tính sự kiện,
/// tài nguyên ngoài, các kỹ thuật lách bộ lọc CSS/HTML và bảo toàn ảnh nội tuyến <c>cid:</c> an toàn.
/// </summary>
public class HtmlMailSanitizerTests
{
    /// <summary>
    /// Xác nhận các thẻ nguy hiểm (<c>&lt;script&gt;</c>, <c>&lt;iframe&gt;</c>, <c>&lt;object&gt;</c>, <c>&lt;embed&gt;</c>, <c>&lt;svg&gt;</c>)
    /// và các thuộc tính sự kiện (<c>onclick</c>, <c>onmouseover</c>, <c>onerror</c>) đều bị gỡ bỏ.
    /// </summary>
    [Fact]
    public void RemovesDangerousTagsAndInlineEventHandlers()
    {
        const string unsafeHtml = """
            <html>
            <head><meta http-equiv="refresh" content="0;url=https://evil.example"><link rel="stylesheet" href="https://evil.example/a.css"></head>
            <body>
                <p onclick="alert(1)" onmouseover='steal()'>Xin chào</p>
                <script>alert('xss')</script>
                <iframe src="https://evil.example"></iframe>
                <object data="https://evil.example/a.swf"></object>
                <embed src="https://evil.example/b.swf" />
                <svg onload="alert(2)"><script>bad()</script></svg>
                <img src="x" onerror=alert(3)>
            </body>
            </html>
            """;

        string sanitized = HtmlMailSanitizer.Sanitize(unsafeHtml);

        Assert.Contains("Xin chào", sanitized);
        Assert.DoesNotContain("<script", sanitized, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("<iframe", sanitized, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("<object", sanitized, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("<embed", sanitized, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("<svg", sanitized, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("onclick", sanitized, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("onmouseover", sanitized, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("onerror", sanitized, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("evil.example", sanitized, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Content-Security-Policy", sanitized);
        Assert.Contains("charset=\"utf-8\"", sanitized);
    }

    /// <summary>
    /// Xác nhận các giao thức nguy hiểm (<c>javascript:</c>, <c>vbscript:</c>), ảnh ngoài, SVG base64
    /// và chỉ thị CSS cũ (<c>expression</c>, <c>behavior</c>, <c>@import</c>) đều bị vô hiệu hóa.
    /// </summary>
    [Fact]
    public void BlocksRemoteResourcesAndUnsafeLinksAndLegacyCssVectors()
    {
        const string html = """
            <a href="javascript:alert(1)">Click 1</a>
            <a href="&#106;avascript:alert(2)">Click 2</a>
            <a href="vbscript:msgbox(1)">Click 3</a>
            <a href="https://example.org">Safe link display</a>
            <img src="https://tracker.example/pixel.png" />
            <img src="data:image/svg+xml;base64,PHN2Zz48L3N2Zz4=" />
            <div style="background: url(https://tracker.example/bg.png); width: expression(alert(1)); behavior: url(xss.htc);">Nội dung</div>
            <style>@import url("https://evil.example/s.css");</style>
            """;

        string sanitized = HtmlMailSanitizer.Sanitize(html);

        Assert.DoesNotContain("javascript:", sanitized, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("vbscript:", sanitized, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("tracker.example", sanitized, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("evil.example", sanitized, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("data:image/svg+xml", sanitized, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("expression(", sanitized, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("behavior:", sanitized, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("@import", sanitized, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("https://example.org", sanitized);
        Assert.Contains("Nội dung", sanitized);
    }

    /// <summary>
    /// Đảm bảo mã <c>cid:</c> hợp lệ được thay bằng <c>data:image/...;base64,...</c>,
    /// còn mã thiếu hoặc sai cú pháp phần trăm sẽ bị xóa sạch an toàn.
    /// </summary>
    [Fact]
    public void ResolvesKnownCidInlineImagesAndSafelyClearsUnknownOrMalformedCids()
    {
        var inlineImages = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["logo@example.org"] = "data:image/png;base64,iVBORw0KGgo="
        };

        const string html = """
            <p><img src="cid:logo@example.org" /></p>
            <p><img src='cid:missing@example.org' /></p>
            <p><img src="cid:100%invalid" /></p>
            """;

        string sanitized = HtmlMailSanitizer.Sanitize(html, inlineImages);

        Assert.Contains("src=\"data:image/png;base64,iVBORw0KGgo=\"", sanitized);
        Assert.DoesNotContain("cid:logo@example.org", sanitized);
        Assert.DoesNotContain("cid:missing@example.org", sanitized);
        Assert.DoesNotContain("cid:100%invalid", sanitized);
    }

    /// <summary>
    /// Kiểm tra phòng thủ trước các chiêu tấn công nâng cao: thuộc tính ngăn cách bằng <c>/</c>,
    /// thẻ lồng nhau (<c>&lt;sc&lt;script&gt;</c>), chú thích điều kiện IE, CSS mã hóa/thoát ký tự và data URI giả base64.
    /// </summary>
    [Fact]
    public void BlocksSlashSeparatedAttributesNestedTagsConditionalCommentsAndEncodedCssAttacks()
    {
        const string attackHtml = """
            <img/onerror="alert(1)" src="x" />
            <img/src="https://tracker.example/pixel.png" />
            <a/href="javascript:alert(2)">Trap</a>
            <sc<script></script>ript>alert(3)</script>
            <script>alert(6)
            <!--[if IE]><script>alert(7)</script><![endif]-->
            <div style="width: expr&#101;ssion(alert(4)); background: url&#40;https://tracker.example/a.png&#41;;">Text A</div>
            <div style="background: u/*x*/rl(https://tracker.example/b.png); width: exp\72 ession(alert(5));">Text B</div>
            <img src="data:image/png;charset=utf-8,not-base64" />
            """;

        string sanitized = HtmlMailSanitizer.Sanitize(attackHtml);

        Assert.DoesNotContain("onerror", sanitized, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("javascript:", sanitized, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("tracker.example", sanitized, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("<script", sanitized, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("alert(6)", sanitized, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("alert(7)", sanitized, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("alert(4)", sanitized, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("alert(5)", sanitized, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("not-base64", sanitized, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Đảm bảo khi trung hòa các đoạn CSS độc hại bị làm rối, phần chữ và thuộc tính CSS an toàn (như màu chữ) vẫn được giữ lại.
    /// </summary>
    [Fact]
    public void PreservesSafeTextWhileNeutralizingObfuscatedCssAttacks()
    {
        const string html = """
            <div style="color: #1e1b4b; width: expr&#101;ssion(alert(4)); background: url&#40;https://tracker.example/a.png&#41;;">Text A</div>
            <div style="background: u/*x*/rl(https://tracker.example/b.png); width: exp\72 ession(alert(5));">Text B</div>
            <!--[if IE]><script>alert(7)</script><![endif]-->
            """;

        string sanitized = HtmlMailSanitizer.Sanitize(html);

        Assert.Contains("Text A", sanitized);
        Assert.Contains("Text B", sanitized);
        Assert.Contains("#1e1b4b", sanitized);
        Assert.DoesNotContain("tracker.example", sanitized, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("alert(", sanitized, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Kiểm tra giải mã đúng <c>cid:</c> có khoảng trắng đệm hai bên và không cắt mất nội dung phía sau
    /// khi trong thân thư có chuỗi văn bản chứa thẻ <c>&lt;/body&gt;</c>.
    /// </summary>
    [Fact]
    public void ResolvesWhitespacePaddedCidAndPreservesBodyContainingLiteralClosingBodyTag()
    {
        var inlineImages = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["logo@example.org"] = "data:image/png;base64,iVBORw0KGgo="
        };

        const string html = """
            <html>
            <body>
                <p><img src=" cid:logo@example.org " /></p>
                <p>Literal text: &lt;/body&gt; and </body> still inside</p>
                <p>Trailing paragraph</p>
            </body>
            </html>
            """;

        string sanitized = HtmlMailSanitizer.Sanitize(html, inlineImages);

        Assert.Contains("data:image/png;base64,iVBORw0KGgo=", sanitized);
        Assert.Contains("Trailing paragraph", sanitized);
    }

    /// <summary>
    /// Xác nhận vòng lặp làm sạch CSS chặn đứng kỹ thuật chèn lồng lệnh để tái tạo lại
    /// từ khóa nguy hiểm (<c>expression</c>, <c>@import</c>, <c>behavior:</c>) sau lượt xóa đầu tiên.
    /// </summary>
    [Fact]
    public void BlocksNestedAndInterleavedCssDirectiveReconstructionAttacks()
    {
        const string attackHtml = """
            <div style="width: exprbehavior:x;ession (alert(1));">Text A</div>
            <div style="width: expexpression(a)ression (alert(2));">Text B</div>
            <style>@imbehavior:x;port "https://evil.example/a.css";</style>
            <div style="behavbehavior:x;ior: url(xss.htc); width: expression (alert(3));">Text C</div>
            """;

        string sanitized = HtmlMailSanitizer.Sanitize(attackHtml);

        Assert.Contains("Text A", sanitized);
        Assert.Contains("Text B", sanitized);
        Assert.Contains("Text C", sanitized);
        Assert.DoesNotContain("expression", sanitized, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("@import", sanitized, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("behavior:", sanitized, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("xss.htc", sanitized, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("alert(3)", sanitized, StringComparison.OrdinalIgnoreCase);
    }
}
