namespace EmailClient.Entities;

/// <summary>
/// Nội dung đầy đủ của một thư sau khi đã tải xong, giải mã ảnh nội tuyến và làm sạch HTML
/// để tầng giao diện có thể hiển thị an toàn.
/// </summary>
public sealed class MailDetail
{
    /// <summary>Khóa định danh ổn định của thư trên máy chủ.</summary>
    public required MailMessageReference Reference { get; init; }

    /// <summary>Chuỗi hiển thị người gửi (ví dụ: <c>Nguyễn Văn A &lt;a@example.org&gt;</c>).</summary>
    public string From { get; init; } = string.Empty;

    /// <summary>Chuỗi hiển thị danh sách người nhận ở trường To.</summary>
    public string To { get; init; } = string.Empty;

    /// <summary>Địa chỉ ưu tiên dùng khi bấm Trả lời (lấy từ header Reply-To nếu hợp lệ, ngược lại lấy From).</summary>
    public string ReplyToAddress { get; init; } = string.Empty;

    /// <summary>Tiêu đề của bức thư.</summary>
    public string Subject { get; init; } = string.Empty;

    /// <summary>Ngày giờ gửi thư kèm thông tin múi giờ.</summary>
    public DateTimeOffset Date { get; init; }

    /// <summary>Nội dung dạng văn bản thuần (Plain Text), có thể là <c>null</c> nếu thư chỉ có HTML.</summary>
    public string? TextBody { get; init; }

    /// <summary>Nội dung HTML đã được làm sạch bảo mật và thay ảnh <c>cid:</c> bằng <c>data:</c> URI an toàn.</summary>
    public string? HtmlBody { get; init; }

    /// <summary>Giá trị header <c>Message-ID</c> gốc dùng làm <c>In-Reply-To</c> khi trả lời theo chuẩn RFC 5322.</summary>
    public string? MessageId { get; init; }

    /// <summary>Danh sách các <c>Message-ID</c> trước đó trong chuỗi hội thoại (header <c>References</c>).</summary>
    public IReadOnlyList<string> References { get; init; } = [];

    /// <summary>Danh sách các tệp đính kèm đã giải mã sẵn để người dùng tải xuống.</summary>
    public IReadOnlyList<MailAttachment> Attachments { get; init; } = [];

    /// <summary>Cho biết ứng dụng đã gắn cờ đã đọc (<c>MessageFlags.Seen</c>) thành công lên máy chủ hay chưa.</summary>
    public bool MarkedAsRead { get; init; }

    /// <summary>Thuộc tính tiện ích kiểm tra thư có nội dung HTML khả dụng để hiển thị hay không.</summary>
    public bool HasHtml => !string.IsNullOrWhiteSpace(HtmlBody);
}
