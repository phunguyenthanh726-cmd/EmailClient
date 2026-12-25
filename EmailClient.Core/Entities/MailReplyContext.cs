namespace EmailClient.Entities;

/// <summary>
/// Thông tin điền sẵn cho cửa sổ trả lời thư theo chuẩn RFC 5322,
/// giúp Gmail gom đúng bức thư trả lời vào cùng một chuỗi hội thoại.
/// </summary>
public sealed class MailReplyContext
{
    /// <summary>Địa chỉ người nhận thư trả lời (ưu tiên trường Reply-To, dự phòng về From của thư gốc).</summary>
    public required string Recipient { get; init; }

    /// <summary>Tiêu đề thư trả lời đã được chuẩn hóa để luôn có một tiền tố <c>Re:</c>.</summary>
    public required string Subject { get; init; }

    /// <summary>Mã <c>Message-ID</c> của thư gốc sẽ được ghi vào header <c>In-Reply-To</c>.</summary>
    public string? InReplyTo { get; init; }

    /// <summary>Danh sách các <c>Message-ID</c> tích lũy qua nhiều lượt trao đổi cho header <c>References</c>.</summary>
    public IReadOnlyList<string> References { get; init; } = [];
}
