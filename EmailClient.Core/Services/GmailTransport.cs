using System.Diagnostics;
using System.Net.Sockets;
using EmailClient.Entities;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Net.Pop3;
using MailKit.Net.Smtp;
using MailKit.Search;
using MimeKit;

namespace EmailClient.Services;

/// <summary>Mỗi thao tác tạo kết nối riêng và đóng kết nối trước khi trả về.</summary>
internal sealed class GmailTransport(
    Func<ISmtpClient> createAuthSmtpClient,
    Func<ISmtpClient> createSendSmtpClient,
    Func<IImapClient> createImapClient,
    Func<IPop3Client> createPop3Client)
{
    public const string DefaultSmtpLogPath = "smtp.log";

    public GmailTransport(string smtpLogPath = DefaultSmtpLogPath)
        : this(
            () => new SmtpClient(),
            () => CreateLoggingSmtpClient(smtpLogPath),
            () => new ImapClient(),
            () => new Pop3Client())
    {
    }

    internal GmailTransport(Func<ISmtpClient> createSmtpClient, Func<IImapClient> createImapClient)
        : this(createSmtpClient, createSmtpClient, createImapClient, () => new Pop3Client())
    {
    }

    internal GmailTransport(
        Func<ISmtpClient> createSmtpClient,
        Func<IImapClient> createImapClient,
        Func<IPop3Client> createPop3Client)
        : this(createSmtpClient, createSmtpClient, createImapClient, createPop3Client)
    {
    }

    public async Task VerifyCredentialsAsync(
        MailCredentials credentials,
        ReceiveProtocol protocol,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        using (var smtp = createAuthSmtpClient())
        {
            await RunAuthenticatedAsync(smtp, GmailServer.Smtp, credentials, cancellationToken);
        }

        cancellationToken.ThrowIfCancellationRequested();
        if (protocol == ReceiveProtocol.Pop3)
        {
            using var pop3 = createPop3Client();
            await RunAuthenticatedAsync(pop3, GmailServer.Pop3, credentials, cancellationToken);
            return;
        }

        using var imap = createImapClient();
        await RunAuthenticatedAsync(imap, GmailServer.Imap, credentials, cancellationToken);
    }

    public async Task SendAsync(MailCredentials credentials, MimeMessage message, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        using var smtp = createSendSmtpClient();
        await RunAuthenticatedAsync(smtp, GmailServer.Smtp, credentials, cancellationToken,
            () => smtp.SendAsync(new SendRequest(message), cancellationToken));
    }

    public Task<IReadOnlyList<MailSummary>> GetInboxSummariesAsync(
        MailCredentials credentials,
        ReceiveProtocol protocol,
        bool onlyUnread,
        int maxMessageCount,
        CancellationToken cancellationToken)
    {
        return protocol == ReceiveProtocol.Pop3
            ? GetPop3SummariesAsync(credentials, maxMessageCount, cancellationToken)
            : GetImapSummariesAsync(credentials, onlyUnread, maxMessageCount, cancellationToken);
    }

    public Task<(MailDetail Detail, string? Warning)> GetMessageDetailAsync(
        MailCredentials credentials,
        MailMessageReference reference,
        CancellationToken cancellationToken)
    {
        return reference.Protocol == ReceiveProtocol.Pop3
            ? GetPop3MessageDetailAsync(credentials, reference, cancellationToken)
            : GetImapMessageDetailAsync(credentials, reference, cancellationToken);
    }

    private async Task<IReadOnlyList<MailSummary>> GetImapSummariesAsync(
        MailCredentials credentials,
        bool onlyUnread,
        int maxMessageCount,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        using var imap = createImapClient();
        IReadOnlyList<MailSummary> summaries = [];

        await RunAuthenticatedAsync(imap, GmailServer.Imap, credentials, cancellationToken, async () =>
        {
            var inbox = imap.Inbox;
            await inbox.OpenAsync(FolderAccess.ReadOnly, cancellationToken);

            var query = onlyUnread ? SearchQuery.NotSeen : SearchQuery.All;
            var matchingUids = await inbox.SearchAsync(query, cancellationToken);
            if (matchingUids.Count == 0)
            {
                return;
            }

            var latestUids = matchingUids
                .OrderByDescending(uid => uid.Id)
                .Take(maxMessageCount)
                .ToList();

            var fetchRequest = new FetchRequest(
                MessageSummaryItems.Envelope
                | MessageSummaryItems.Flags
                | MessageSummaryItems.UniqueId
                | MessageSummaryItems.InternalDate);
            var fetched = await inbox.FetchAsync(latestUids, fetchRequest, cancellationToken);

            uint uidValidity = inbox.UidValidity;
            summaries = fetched
                .OrderByDescending(item => item.UniqueId.Id)
                .Select(item => MailMessageParser.ToSummary(item, uidValidity))
                .ToList();
        });

        return summaries;
    }

    private async Task<IReadOnlyList<MailSummary>> GetPop3SummariesAsync(
        MailCredentials credentials,
        int maxMessageCount,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        using var pop3 = createPop3Client();
        List<MailSummary> summaries = [];

        await RunAuthenticatedAsync(pop3, GmailServer.Pop3, credentials, cancellationToken, async () =>
        {
            int count = pop3.Count;
            if (count <= 0)
            {
                return;
            }

            var uids = await pop3.GetMessageUidsAsync(cancellationToken);
            int effectiveCount = Math.Min(count, uids.Count);
            int stopIndex = Math.Max(0, effectiveCount - maxMessageCount);

            for (int index = effectiveCount - 1; index >= stopIndex; index--)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (string.IsNullOrWhiteSpace(uids[index]))
                {
                    continue;
                }

                using var message = await pop3.GetMessageAsync(index, cancellationToken);
                summaries.Add(MailMessageParser.ToSummary(message, uids[index]));
            }
        });

        return summaries;
    }

    private async Task<(MailDetail Detail, string? Warning)> GetImapMessageDetailAsync(
        MailCredentials credentials,
        MailMessageReference reference,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var imapRef = reference.Imap!;
        using var imap = createImapClient();
        MailDetail? detail = null;
        string? warning = null;

        await RunAuthenticatedAsync(imap, GmailServer.Imap, credentials, cancellationToken, async () =>
        {
            var inbox = imap.Inbox;
            await inbox.OpenAsync(FolderAccess.ReadWrite, cancellationToken);

            if (inbox.UidValidity != imapRef.UidValidity)
            {
                throw new MailMessageNotFoundException(
                    "Hộp thư đã thay đổi trên máy chủ (UIDVALIDITY không khớp). Vui lòng nhấn Làm mới.");
            }

            var uid = new UniqueId(imapRef.UidValidity, imapRef.Uid);
            MimeMessage message;
            try
            {
                message = await inbox.GetMessageAsync(uid, cancellationToken);
            }
            catch (MessageNotFoundException)
            {
                throw new MailMessageNotFoundException(
                    "Không tìm thấy thư trên máy chủ. Có thể thư đã bị xóa hoặc di chuyển; vui lòng nhấn Làm mới.");
            }

            using (message)
            {
                bool markedAsRead = false;
                try
                {
                    await inbox.AddFlagsAsync(uid, MessageFlags.Seen, silent: true, cancellationToken);
                    markedAsRead = true;
                }
                catch (Exception ex) when (ex is IOException or SocketException or TimeoutException
                    or ProtocolException or CommandException)
                {
                    Debug.WriteLine($"MarkSeen: {ex.GetType().Name}");
                    warning = "Đã tải nội dung thư nhưng chưa thể đồng bộ trạng thái đã đọc lên Gmail.";
                }

                detail = MailMessageParser.ToDetail(message, reference, markedAsRead);
            }
        });

        return (detail!, warning);
    }

    private async Task<(MailDetail Detail, string? Warning)> GetPop3MessageDetailAsync(
        MailCredentials credentials,
        MailMessageReference reference,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        using var pop3 = createPop3Client();
        MailDetail? detail = null;

        await RunAuthenticatedAsync(pop3, GmailServer.Pop3, credentials, cancellationToken, async () =>
        {
            var uids = await pop3.GetMessageUidsAsync(cancellationToken);
            int index = -1;
            for (int i = 0; i < uids.Count; i++)
            {
                if (string.Equals(uids[i]?.Trim(), reference.Pop3Uid, StringComparison.Ordinal))
                {
                    index = i;
                    break;
                }
            }

            if (index < 0)
            {
                throw new MailMessageNotFoundException(
                    "Không tìm thấy thư trên máy chủ POP3. Vui lòng nhấn Làm mới.");
            }

            using var message = await pop3.GetMessageAsync(index, cancellationToken);
            detail = MailMessageParser.ToDetail(message, reference, markedAsRead: false);
        });

        return (detail!, null);
    }

    internal static ISmtpClient CreateLoggingSmtpClient(string logPath)
    {
        try
        {
            var logger = new ProtocolLogger(logPath, append: true) { RedactSecrets = true };
            return new SmtpClient(logger);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Debug.WriteLine($"SmtpLogger: {ex.GetType().Name}");
            return new SmtpClient();
        }
    }

    // Khi chỉ kiểm tra đăng nhập, không có thao tác nào sau bước xác thực.
    private static async Task RunAuthenticatedAsync(
        IMailService client,
        GmailServer server,
        MailCredentials credentials,
        CancellationToken cancellationToken,
        Func<Task>? operation = null)
    {
        try
        {
            await client.ConnectAsync(server.Host, server.Port, server.Security, cancellationToken);
            await client.AuthenticateAsync(credentials.Email, credentials.AppPassword, cancellationToken);

            if (operation is not null)
            {
                await operation();
            }
        }
        finally
        {
            await DisconnectSafelyAsync(client);
        }
    }

    private static async Task DisconnectSafelyAsync(IMailService client)
    {
        if (!client.IsConnected)
        {
            return;
        }

        // Giới hạn thời gian chờ QUIT/LOGOUT. Lỗi lúc đóng không thay đổi kết quả thao tác chính.
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        try
        {
            await client.DisconnectAsync(quit: true, timeout.Token);
        }
        catch (Exception ex) when (ex is IOException or SocketException or TimeoutException
            or ProtocolException or CommandException or OperationCanceledException)
        {
            Debug.WriteLine($"Disconnect: {ex.GetType().Name}");
        }
    }
}
