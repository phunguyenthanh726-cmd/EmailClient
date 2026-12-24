namespace EmailClient.Entities;

/// <summary>Nội dung và các tệp đã chọn tại thời điểm bấm Gửi.</summary>
public sealed class MailDraft
{
    public required string Recipient { get; init; }
    public string Subject { get; init; } = string.Empty;
    public string Body { get; init; } = string.Empty;
    public bool IsHtml { get; init; }
    public IReadOnlyList<string> AttachmentPaths { get; init; } = [];
    public string? InlineImagePath { get; init; }
    public string? InReplyTo { get; init; }
    public IReadOnlyList<string> References { get; init; } = [];
}
