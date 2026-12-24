namespace EmailClient.Entities;

/// <summary>Thông tin trả lời thư chuẩn RFC 5322 để Gmail gom đúng chuỗi hội thoại.</summary>
public sealed class MailReplyContext
{
    public required string Recipient { get; init; }
    public required string Subject { get; init; }
    public string? InReplyTo { get; init; }
    public IReadOnlyList<string> References { get; init; } = [];
}
