namespace EmailClient.Entities;

/// <summary>
/// Bản chụp (snapshot) nội dung và danh sách tệp mà người dùng đã chọn tại thời điểm bấm nút Gửi.
/// </summary>
public sealed class MailDraft
{
    /// <summary>Địa chỉ email người nhận duy nhất (có thể kèm tên hiển thị).</summary>
    public required string Recipient { get; init; }

    /// <summary>Tiêu đề thư do người dùng nhập (được phép để trống).</summary>
    public string Subject { get; init; } = string.Empty;

    /// <summary>Nội dung thân thư (văn bản thuần hoặc mã HTML tùy theo <see cref="IsHtml"/>).</summary>
    public string Body { get; init; } = string.Empty;

    /// <summary>Nếu <c>true</c> thì nội dung được gửi ở định dạng HTML; ngược lại là văn bản thuần.</summary>
    public bool IsHtml { get; init; }

    /// <summary>Danh sách đường dẫn tệp đính kèm trên máy tính cục bộ.</summary>
    public IReadOnlyList<string> AttachmentPaths { get; init; } = [];

    /// <summary>Đường dẫn ảnh sẽ nhúng trực tiếp vào nội dung HTML qua <c>cid:</c> (nếu người dùng có chọn).</summary>
    public string? InlineImagePath { get; init; }

    /// <summary>Mã <c>Message-ID</c> của thư đang được trả lời để gắn vào header <c>In-Reply-To</c>.</summary>
    public string? InReplyTo { get; init; }

    /// <summary>Chuỗi các <c>Message-ID</c> của hội thoại cũ để gắn vào header <c>References</c>.</summary>
    public IReadOnlyList<string> References { get; init; } = [];
}
