namespace EmailClient.Entities;

/// <summary>Khóa định danh ổn định của một thư trên máy chủ (IMAP dùng UID + UIDVALIDITY, POP3 dùng UIDL).</summary>
public sealed record MailMessageReference
{
    private MailMessageReference(
        ReceiveProtocol protocol,
        ImapMessageReference? imap,
        string? pop3Uid,
        Guid? sessionId)
    {
        Protocol = protocol;
        Imap = imap;
        Pop3Uid = pop3Uid;
        SessionId = sessionId;
    }

    public ReceiveProtocol Protocol { get; }
    public ImapMessageReference? Imap { get; }
    public string? Pop3Uid { get; }
    public Guid? SessionId { get; }

    public static MailMessageReference ForImap(uint uid, uint uidValidity, Guid? sessionId = null)
        => new(ReceiveProtocol.Imap, new ImapMessageReference(uid, uidValidity), null, sessionId);

    public static MailMessageReference ForPop3(string uid, Guid? sessionId = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(uid);
        return new(ReceiveProtocol.Pop3, null, uid.Trim(), sessionId);
    }

    public MailMessageReference WithSession(Guid sessionId)
        => new(Protocol, Imap, Pop3Uid, sessionId);
}
