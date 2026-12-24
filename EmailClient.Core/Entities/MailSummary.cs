namespace EmailClient.Entities;

public sealed class MailSummary
{
    public required MailMessageReference Reference { get; init; }
    public string From { get; init; } = string.Empty;
    public string Subject { get; init; } = string.Empty;
    public DateTimeOffset Date { get; init; }

    /// <summary>Giá trị null khi máy chủ không cung cấp cờ Seen (ví dụ POP3).</summary>
    public bool? IsRead { get; init; }
}
