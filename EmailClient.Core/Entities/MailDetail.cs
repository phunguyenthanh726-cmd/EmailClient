namespace EmailClient.Entities;

/// <summary>Nội dung chi tiết của một thư đã tải xong và an toàn để hiển thị trên giao diện.</summary>
public sealed class MailDetail
{
    public required MailMessageReference Reference { get; init; }
    public string From { get; init; } = string.Empty;
    public string To { get; init; } = string.Empty;
    public string ReplyToAddress { get; init; } = string.Empty;
    public string Subject { get; init; } = string.Empty;
    public DateTimeOffset Date { get; init; }
    public string? TextBody { get; init; }
    public string? HtmlBody { get; init; }
    public string? MessageId { get; init; }
    public IReadOnlyList<string> References { get; init; } = [];
    public IReadOnlyList<MailAttachment> Attachments { get; init; } = [];
    public bool MarkedAsRead { get; init; }

    public bool HasHtml => !string.IsNullOrWhiteSpace(HtmlBody);
}
