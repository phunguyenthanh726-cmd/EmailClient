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

/// <summary>
/// Quản lý trực tiếp vòng đời kết nối MailKit tới Gmail (SMTP, IMAP, POP3).
/// </summary>
/// <remarks>
/// Thiết kế an toàn: mỗi thao tác đều tạo một kết nối riêng, xác thực, thực hiện công việc,
/// sau đó ngắt kết nối (QUIT/LOGOUT) và giải phóng bộ nhớ (<c>Dispose</c>) trước khi trả về.
/// Các hàm <c>Func&lt;...&gt;</c> tạo client được truyền qua primary constructor giúp dễ thay thế
/// bằng đối tượng giả lập (mock) trong bộ kiểm thử tự động.
/// </remarks>
/// <param name="createAuthSmtpClient">Hàm tạo SMTP client dùng riêng cho bước kiểm tra đăng nhập.</param>
/// <param name="createSendSmtpClient">Hàm tạo SMTP client có ghi log dùng riêng khi gửi thư.</param>
/// <param name="createImapClient">Hàm tạo IMAP client.</param>
/// <param name="createPop3Client">Hàm tạo POP3 client.</param>
internal sealed class GmailTransport(
    Func<ISmtpClient> createAuthSmtpClient,
    Func<ISmtpClient> createSendSmtpClient,
    Func<IImapClient> createImapClient,
    Func<IPop3Client> createPop3Client)
{
    /// <summary>Đường dẫn tệp nhật ký phiên SMTP mặc định.</summary>
    public const string DefaultSmtpLogPath = "smtp.log";

    /// <summary>
    /// Khởi tạo lớp vận chuyển thật dùng cho ứng dụng WinForms.
    /// </summary>
    /// <param name="smtpLogPath">Đường dẫn tệp ghi nhật ký giao thức SMTP (mặc định là <c>smtp.log</c>).</param>
    public GmailTransport(string smtpLogPath = DefaultSmtpLogPath)
        : this(
            () => new SmtpClient(),
            () => CreateLoggingSmtpClient(smtpLogPath),
            () => new ImapClient(),
            () => new Pop3Client())
    {
    }

    /// <summary>
    /// Constructor nội bộ tiện lợi cho kiểm thử chỉ cần giả lập SMTP và IMAP.
    /// </summary>
    /// <param name="createSmtpClient">Hàm tạo SMTP client giả lập.</param>
    /// <param name="createImapClient">Hàm tạo IMAP client giả lập.</param>
    internal GmailTransport(Func<ISmtpClient> createSmtpClient, Func<IImapClient> createImapClient)
        : this(createSmtpClient, createSmtpClient, createImapClient, () => new Pop3Client())
    {
    }

    /// <summary>
    /// Constructor nội bộ tiện lợi cho kiểm thử cần giả lập đủ SMTP, IMAP và POP3.
    /// </summary>
    /// <param name="createSmtpClient">Hàm tạo SMTP client giả lập.</param>
    /// <param name="createImapClient">Hàm tạo IMAP client giả lập.</param>
    /// <param name="createPop3Client">Hàm tạo POP3 client giả lập.</param>
    internal GmailTransport(
        Func<ISmtpClient> createSmtpClient,
        Func<IImapClient> createImapClient,
        Func<IPop3Client> createPop3Client)
        : this(createSmtpClient, createSmtpClient, createImapClient, createPop3Client)
    {
    }

    /// <summary>
    /// Kiểm tra thông tin đăng nhập lần lượt trên máy chủ SMTP và máy chủ nhận thư đã chọn (IMAP hoặc POP3).
    /// </summary>
    /// <param name="credentials">Tài khoản Gmail và mật khẩu ứng dụng cần xác thực.</param>
    /// <param name="protocol">Giao thức nhận thư người dùng muốn sử dụng.</param>
    /// <param name="cancellationToken">Tín hiệu hủy thao tác bất đồng bộ.</param>
    /// <returns>Tác vụ hoàn tất khi cả hai máy chủ đều chấp nhận xác thực.</returns>
    public async Task VerifyCredentialsAsync(
        MailCredentials credentials,
        ReceiveProtocol protocol,
        CancellationToken cancellationToken)
    {
        // Bước 1: Kiểm tra xác thực với máy chủ gửi SMTP trước.
        cancellationToken.ThrowIfCancellationRequested();
        using (var smtp = createAuthSmtpClient())
        {
            await RunAuthenticatedAsync(smtp, GmailServer.Smtp, credentials, cancellationToken);
        }

        // Bước 2: Chỉ khi SMTP thành công mới kiểm tra tiếp máy chủ nhận (POP3 hoặc IMAP).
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

    /// <summary>
    /// Mở một phiên SMTP riêng (có ghi log che mật khẩu), gửi bức thư rồi đóng kết nối.
    /// </summary>
    /// <param name="credentials">Tài khoản Gmail dùng để đăng nhập SMTP.</param>
    /// <param name="message">Bức thư chuẩn MIME đã sẵn sàng gửi.</param>
    /// <param name="cancellationToken">Tín hiệu hủy thao tác bất đồng bộ.</param>
    /// <returns>Tác vụ đại diện cho quá trình gửi thư.</returns>
    public async Task SendAsync(MailCredentials credentials, MimeMessage message, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        using var smtp = createSendSmtpClient();
        await RunAuthenticatedAsync(smtp, GmailServer.Smtp, credentials, cancellationToken,
            () => smtp.SendAsync(new SendRequest(message), cancellationToken));
    }

    /// <summary>
    /// Điều hướng yêu cầu tải danh sách hộp thư đến sang đúng giao thức (IMAP hoặc POP3).
    /// </summary>
    /// <param name="credentials">Tài khoản Gmail.</param>
    /// <param name="protocol">Giao thức nhận thư đang dùng.</param>
    /// <param name="onlyUnread">Chỉ lọc thư chưa đọc (chỉ áp dụng cho IMAP).</param>
    /// <param name="maxMessageCount">Số thư mới nhất tối đa cần lấy.</param>
    /// <param name="cancellationToken">Tín hiệu hủy thao tác bất đồng bộ.</param>
    /// <returns>Danh sách tóm tắt thư mới nhất ở đầu danh sách.</returns>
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

    /// <summary>
    /// Điều hướng yêu cầu tải nội dung đầy đủ của một thư sang đúng giao thức dựa trên <paramref name="reference"/>.
    /// </summary>
    /// <param name="credentials">Tài khoản Gmail.</param>
    /// <param name="reference">Khóa định danh ổn định của thư cần mở.</param>
    /// <param name="cancellationToken">Tín hiệu hủy thao tác bất đồng bộ.</param>
    /// <returns>Bộ giá trị gồm chi tiết thư đã làm sạch và cảnh báo phụ (nếu có).</returns>
    public Task<(MailDetail Detail, string? Warning)> GetMessageDetailAsync(
        MailCredentials credentials,
        MailMessageReference reference,
        CancellationToken cancellationToken)
    {
        return reference.Protocol == ReceiveProtocol.Pop3
            ? GetPop3MessageDetailAsync(credentials, reference, cancellationToken)
            : GetImapMessageDetailAsync(credentials, reference, cancellationToken);
    }

    /// <summary>
    /// Tải danh sách thư tóm tắt qua IMAP bằng cách tìm kiếm trực tiếp trên máy chủ rồi fetch siêu dữ liệu.
    /// </summary>
    /// <param name="credentials">Tài khoản Gmail.</param>
    /// <param name="onlyUnread">Nếu <c>true</c> thì tìm bằng <c>SearchQuery.NotSeen</c>; ngược lại lấy tất cả.</param>
    /// <param name="maxMessageCount">Số lượng thư mới nhất tối đa cần lấy.</param>
    /// <param name="cancellationToken">Tín hiệu hủy thao tác bất đồng bộ.</param>
    /// <returns>Danh sách <see cref="MailSummary"/> sắp xếp giảm dần theo UID (mới nhất trước).</returns>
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
            // Mở hộp thư ở chế độ ReadOnly vì chỉ đọc danh sách, không thay đổi cờ của thư nào.
            var inbox = imap.Inbox;
            await inbox.OpenAsync(FolderAccess.ReadOnly, cancellationToken);

            // Lọc trực tiếp trên máy chủ IMAP để giảm băng thông tải về.
            var query = onlyUnread ? SearchQuery.NotSeen : SearchQuery.All;
            var matchingUids = await inbox.SearchAsync(query, cancellationToken);
            if (matchingUids.Count == 0)
            {
                return;
            }

            // Chỉ lấy `maxMessageCount` thư có UID lớn nhất (thư mới nhất).
            var latestUids = matchingUids
                .OrderByDescending(uid => uid.Id)
                .Take(maxMessageCount)
                .ToList();

            // Chỉ tải các thông tin tóm tắt (tiêu đề, người gửi, ngày, cờ Seen) thay vì tải cả thân thư và tệp đính kèm.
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

    /// <summary>
    /// Tải danh sách thư tóm tắt qua POP3 bằng cách duyệt ngược từ thư mới nhất theo mã UIDL.
    /// </summary>
    /// <param name="credentials">Tài khoản Gmail.</param>
    /// <param name="maxMessageCount">Số thư mới nhất tối đa cần tải.</param>
    /// <param name="cancellationToken">Tín hiệu hủy thao tác bất đồng bộ.</param>
    /// <returns>Danh sách <see cref="MailSummary"/> với <c>IsRead = null</c> (do POP3 không có cờ Seen).</returns>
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

            // Lấy danh sách UIDL ổn định; dùng Math.Min để an toàn nếu máy chủ trả về ít UID hơn số lượng báo cáo.
            var uids = await pop3.GetMessageUidsAsync(cancellationToken);
            int effectiveCount = Math.Min(count, uids.Count);
            int stopIndex = Math.Max(0, effectiveCount - maxMessageCount);

            // Duyệt ngược từ chỉ số cao nhất xuống thấp nhất để thư mới nhất nằm trên cùng.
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

    /// <summary>
    /// Tải chi tiết một thư IMAP, kiểm tra <c>UIDVALIDITY</c> và tự động gắn cờ đã đọc (<c>MessageFlags.Seen</c>).
    /// </summary>
    /// <param name="credentials">Tài khoản Gmail.</param>
    /// <param name="reference">Tham chiếu IMAP gồm <c>Uid</c> và <c>UidValidity</c>.</param>
    /// <param name="cancellationToken">Tín hiệu hủy thao tác bất đồng bộ.</param>
    /// <returns>Chi tiết thư kèm cảnh báo nhẹ nếu tải được thư nhưng lỗi khi đồng bộ cờ đã đọc.</returns>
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
            // Phải mở ReadWrite thì mới gắn cờ MessageFlags.Seen được.
            var inbox = imap.Inbox;
            await inbox.OpenAsync(FolderAccess.ReadWrite, cancellationToken);

            // Bảo vệ người dùng không mở nhầm thư nếu máy chủ vừa đánh lại UID cho thư mục.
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
                // Thử đồng bộ cờ đã đọc; nếu chỉ bước này lỗi thì vẫn trả nội dung thư kèm cảnh báo mềm.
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

                // Chuyển sang MailDetail trước khi rời khối `using (message)` để dữ liệu không phụ thuộc MimeMessage nữa.
                detail = MailMessageParser.ToDetail(message, reference, markedAsRead);
            }
        });

        return (detail!, warning);
    }

    /// <summary>
    /// Tra lại vị trí thư POP3 theo chuỗi <c>UIDL</c> rồi tải toàn bộ nội dung thư.
    /// </summary>
    /// <param name="credentials">Tài khoản Gmail.</param>
    /// <param name="reference">Tham chiếu chứa chuỗi UIDL của thư POP3.</param>
    /// <param name="cancellationToken">Tín hiệu hủy thao tác bất đồng bộ.</param>
    /// <returns>Chi tiết thư với <c>MarkedAsRead = false</c> và cảnh báo bằng <c>null</c>.</returns>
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
            // Tìm lại chỉ số hiện tại của thư khớp với UIDL đã lưu.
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

    /// <summary>
    /// Tạo một <see cref="SmtpClient"/> có gắn <see cref="ProtocolLogger"/> để ghi lại phiên SMTP vào tệp.
    /// </summary>
    /// <remarks>
    /// Thuộc tính <c>RedactSecrets = true</c> giúp tự động che mật khẩu và thông tin nhạy cảm trong log.
    /// Nếu không mở được tệp log (ví dụ bị khóa hoặc thiếu quyền), hàm vẫn trả về <see cref="SmtpClient"/> thường để việc gửi thư không bị chặn.
    /// </remarks>
    /// <param name="logPath">Đường dẫn tệp nhật ký cần ghi nối thêm (append).</param>
    /// <returns>Đối tượng <see cref="ISmtpClient"/> đã sẵn sàng sử dụng.</returns>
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

    /// <summary>
    /// Mẫu dùng chung: kết nối -&gt; xác thực -&gt; chạy thao tác (nếu có) -&gt; luôn ngắt kết nối an toàn trong <c>finally</c>.
    /// </summary>
    /// <param name="client">Client MailKit (SMTP, IMAP hoặc POP3).</param>
    /// <param name="server">Cấu hình máy chủ Gmail tương ứng.</param>
    /// <param name="credentials">Thông tin tài khoản Gmail.</param>
    /// <param name="cancellationToken">Tín hiệu hủy thao tác bất đồng bộ.</param>
    /// <param name="operation">Thao tác cần chạy sau khi đăng nhập; để <c>null</c> khi chỉ kiểm tra đăng nhập.</param>
    /// <returns>Tác vụ hoàn tất sau khi đã ngắt kết nối an toàn.</returns>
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

            // Khi chỉ kiểm tra đăng nhập, không có thao tác nào sau bước xác thực.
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

    /// <summary>
    /// Ngắt kết nối lịch sự với máy chủ (gửi lệnh QUIT/LOGOUT) kèm giới hạn thời gian 5 giây.
    /// </summary>
    /// <remarks>
    /// Mọi lỗi lúc đóng kết nối đều chỉ ghi vào cửa sổ Debug để không bao giờ ghi đè lên kết quả
    /// hoặc ngoại lệ thực sự của thao tác chính.
    /// </remarks>
    /// <param name="client">Client MailKit cần đóng kết nối.</param>
    /// <returns>Tác vụ hoàn tất khi đã cố gắng đóng kết nối xong.</returns>
    private static async Task DisconnectSafelyAsync(IMailService client)
    {
        if (!client.IsConnected)
        {
            return;
        }

        // Giới hạn thời gian chờ QUIT/LOGOUT để ứng dụng không bị treo nếu mạng đột ngột đứt.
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
