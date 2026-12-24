namespace EmailClient.Entities;

public sealed class MailSummary
{
    public ImapMessageReference? ImapReference { get; init; }
    public string From { get; init; } = string.Empty;
    public string Subject { get; init; } = string.Empty;
    public DateTimeOffset Date { get; init; }

    /// <summary>Giá trị null khi máy chủ chưa cung cấp cờ Seen.</summary>
    public bool? IsRead { get; init; }
}
