using System.Text;
using EmailClient.Entities;
using EmailClient.Services;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Net.Pop3;
using MailKit.Net.Smtp;
using MailKit.Search;
using MailKit.Security;
using MimeKit;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace EmailClient.Tests;

/// <summary>
/// Kiểm thử toàn bộ nghiệp vụ nhận thư (IMAP và POP3), lọc chưa đọc, đánh dấu đã đọc,
/// bất biến theo phiên đăng nhập, lưu tệp đính kèm và giải phóng tệp log <c>smtp.log</c> bằng mock NSubstitute.
/// </summary>
public class InboxAndReceiveServiceTests
{
    private readonly MailCredentials _credentials = new("user@example.org", "test-only");
    private readonly ISmtpClient _smtp = Substitute.For<ISmtpClient>();
    private readonly IImapClient _imap = Substitute.For<IImapClient>();
    private readonly IPop3Client _pop3 = Substitute.For<IPop3Client>();
    private readonly IMailFolder _inbox = Substitute.For<IMailFolder>();
    private readonly EmailService _service;

    /// <summary>
    /// Thiết lập bộ mock mặc định cho SMTP, IMAP (kèm thư mục Inbox có <c>UidValidity = 12345</c>) và POP3.
    /// </summary>
    public InboxAndReceiveServiceTests()
    {
        _smtp.IsConnected.Returns(true);
        _imap.IsConnected.Returns(true);
        _pop3.IsConnected.Returns(true);
        _imap.Inbox.Returns(_inbox);
        _inbox.UidValidity.Returns(12345u);
        _service = new EmailService(new GmailTransport(() => _smtp, () => _imap, () => _pop3));
    }

    /// <summary>
    /// Xác nhận khi đăng nhập chọn POP3 thì chỉ kiểm tra SMTP rồi POP3, hoàn toàn không chạm tới IMAP.
    /// </summary>
    [Fact]
    public async Task Pop3SignInChecksSmtpThenPop3AndNeverTouchesImap()
    {
        var result = await _service.SignInAsync(_credentials, ReceiveProtocol.Pop3);

        Assert.True(result.IsSuccess);
        NSubstitute.Received.InOrder(() =>
        {
            _smtp.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
            _smtp.AuthenticateAsync(_credentials.Email, _credentials.AppPassword);
            _smtp.DisconnectAsync(true, Arg.Any<CancellationToken>());
            _smtp.Dispose();
            _pop3.ConnectAsync("pop.gmail.com", 995, SecureSocketOptions.SslOnConnect);
            _pop3.AuthenticateAsync(_credentials.Email, _credentials.AppPassword);
            _pop3.DisconnectAsync(true, Arg.Any<CancellationToken>());
            _pop3.Dispose();
        });
        Assert.Empty(_imap.ReceivedCalls());
    }

    /// <summary>
    /// Đảm bảo lỗi xác thực POP3 sau khi SMTP thành công vẫn làm đăng nhập thất bại và giải phóng POP3 client.
    /// </summary>
    [Fact]
    public async Task Pop3FailureAfterSmtpSuccessFailsLoginAndDisposesPop3()
    {
        _pop3.AuthenticateAsync(_credentials.Email, _credentials.AppPassword)
            .ThrowsAsync(new AuthenticationException("ERR bad password"));

        var result = await _service.SignInAsync(_credentials, ReceiveProtocol.Pop3);

        Assert.False(result.IsSuccess);
        Assert.Contains("App Password", result.ErrorMessage);
        await _pop3.Received(1).DisconnectAsync(true, Arg.Any<CancellationToken>());
        _pop3.Received(1).Dispose();
    }

    /// <summary>
    /// Kiểm tra tải danh sách thư IMAP mở hộp thư ở chế độ ReadOnly, tìm kiếm đúng truy vấn
    /// (<c>NotSeen</c> hoặc <c>All</c>), giới hạn số lượng và sắp xếp giảm dần theo UID.
    /// </summary>
    /// <param name="onlyUnread">Cờ chỉ lọc thư chưa đọc.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ImapInboxFetchUsesServerSearchLimitAndDescendingOrder(bool onlyUnread)
    {
        IList<UniqueId> uids = [new(12345, 10), new(12345, 30), new(12345, 20)];
        _inbox.SearchAsync(Arg.Any<SearchQuery>(), Arg.Any<CancellationToken>()).Returns(uids);

        IList<IMessageSummary> fetched =
        [
            CreateImapSummary(20, "Bob <bob@example.org>", "Cũ hơn", MessageFlags.Seen),
            CreateImapSummary(30, "An <an@example.org>", "Mới nhất", MessageFlags.None)
        ];
        _inbox.FetchAsync(Arg.Any<IList<UniqueId>>(), Arg.Any<IFetchRequest>(), Arg.Any<CancellationToken>())
            .Returns(fetched);

        var result = await _service.GetInboxSummariesAsync(
            _credentials, ReceiveProtocol.Imap, onlyUnread, maxMessageCount: 2);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(2, result.Value.Count);

        Assert.Equal(30u, result.Value[0].Reference.Imap!.Uid);
        Assert.Equal(12345u, result.Value[0].Reference.Imap!.UidValidity);
        Assert.False(result.Value[0].IsRead);
        Assert.Equal("Mới nhất", result.Value[0].Subject);

        Assert.Equal(20u, result.Value[1].Reference.Imap!.Uid);
        Assert.True(result.Value[1].IsRead);

        await _inbox.Received(1).OpenAsync(FolderAccess.ReadOnly, Arg.Any<CancellationToken>());
        var expectedTerm = onlyUnread ? SearchTerm.NotSeen : SearchTerm.All;
        await _inbox.Received(1).SearchAsync(
            Arg.Is<SearchQuery>(q => q.Term == expectedTerm), Arg.Any<CancellationToken>());
        await _inbox.Received(1).FetchAsync(
            Arg.Is<IList<UniqueId>>(list => list.Count == 2 && list[0].Id == 30 && list[1].Id == 20),
            Arg.Any<IFetchRequest>(),
            Arg.Any<CancellationToken>());
        await _imap.Received(1).DisconnectAsync(true, Arg.Any<CancellationToken>());
        _imap.Received(1).Dispose();
    }

    /// <summary>
    /// Xác nhận khi IMAP không tìm thấy thư nào khớp điều kiện thì bỏ qua lệnh Fetch và trả danh sách rỗng.
    /// </summary>
    [Fact]
    public async Task ImapEmptySearchSkipsFetchAndReturnsEmptyList()
    {
        _inbox.SearchAsync(Arg.Any<SearchQuery>(), Arg.Any<CancellationToken>())
            .Returns(new List<UniqueId>());

        var result = await _service.GetInboxSummariesAsync(
            _credentials, ReceiveProtocol.Imap, onlyUnread: true, maxMessageCount: 20);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value!);
        await _inbox.DidNotReceive().FetchAsync(
            Arg.Any<IList<UniqueId>>(), Arg.Any<IFetchRequest>(), Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Kiểm tra tải danh sách thư POP3 duyệt ngược từ thư mới nhất theo UIDL và luôn gán <c>IsRead = null</c>
    /// (bỏ qua tham số lọc chưa đọc vì POP3 không hỗ trợ cờ Seen).
    /// </summary>
    [Fact]
    public async Task Pop3InboxFetchReadsNewestMessagesBackwardsWithUidlAndNullIsRead()
    {
        _pop3.Count.Returns(3);
        _pop3.GetMessageUidsAsync(Arg.Any<CancellationToken>())
            .Returns(["uid-0", "uid-1", "uid-2"]);
        _pop3.GetMessageAsync(2, Arg.Any<CancellationToken>())
            .Returns(_ => CreateMimeMessage("newest@example.org", "Thư mới nhất", "Nội dung 2"));
        _pop3.GetMessageAsync(1, Arg.Any<CancellationToken>())
            .Returns(_ => CreateMimeMessage("second@example.org", "Thư thứ hai", "Nội dung 1"));

        var result = await _service.GetInboxSummariesAsync(
            _credentials, ReceiveProtocol.Pop3, onlyUnread: true, maxMessageCount: 2);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value!.Count);
        Assert.Equal("uid-2", result.Value[0].Reference.Pop3Uid);
        Assert.Equal("Thư mới nhất", result.Value[0].Subject);
        Assert.Null(result.Value[0].IsRead);
        Assert.Equal("uid-1", result.Value[1].Reference.Pop3Uid);
        Assert.Null(result.Value[1].IsRead);

        await _pop3.DidNotReceive().GetMessageAsync(0, Arg.Any<CancellationToken>());
        await _pop3.Received(1).DisconnectAsync(true, Arg.Any<CancellationToken>());
        _pop3.Received(1).Dispose();
    }

    /// <summary>
    /// Xác nhận hộp thư POP3 rỗng trả về danh sách rỗng ngay mà không gửi lệnh lấy UIDL.
    /// </summary>
    [Fact]
    public async Task Pop3EmptyMailboxReturnsEmptyWithoutRequestingUids()
    {
        _pop3.Count.Returns(0);

        var result = await _service.GetInboxSummariesAsync(
            _credentials, ReceiveProtocol.Pop3, onlyUnread: false, maxMessageCount: 20);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value!);
        await _pop3.DidNotReceive().GetMessageUidsAsync(Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Kiểm tra mở thư IMAP sẽ mở thư mục ở chế độ ReadWrite, gắn cờ <c>MessageFlags.Seen</c> (<c>silent: true</c>)
    /// và ngắt kết nối gọn gàng sau khi đọc xong.
    /// </summary>
    [Fact]
    public async Task OpenImapMessageReadsInReadWriteMarksSeenAndDisconnects()
    {
        var uid = new UniqueId(12345, 77);
        _inbox.GetMessageAsync(uid, Arg.Any<CancellationToken>())
            .Returns(_ => CreateMimeMessage("teacher@example.org", "Thông báo", "Chào lớp"));

        var reference = MailMessageReference.ForImap(77, 12345);
        var result = await _service.GetMessageDetailAsync(_credentials, ReceiveProtocol.Imap, reference);

        Assert.True(result.IsSuccess);
        Assert.False(result.HasWarning);
        Assert.True(result.Value!.MarkedAsRead);
        Assert.Equal("Thông báo", result.Value.Subject);
        Assert.Equal("Chào lớp", result.Value.TextBody);

        await _inbox.Received(1).OpenAsync(FolderAccess.ReadWrite, Arg.Any<CancellationToken>());
        await _inbox.Received(1).StoreAsync(
            uid,
            Arg.Is<IStoreFlagsRequest>(req =>
                req.Action == StoreAction.Add
                && req.Flags == MessageFlags.Seen
                && req.Silent),
            Arg.Any<CancellationToken>());
        await _imap.Received(1).DisconnectAsync(true, Arg.Any<CancellationToken>());
        _imap.Received(1).Dispose();
    }

    /// <summary>
    /// Đảm bảo nếu bước gắn cờ đã đọc lên IMAP bị lỗi mạng thì vẫn trả về nội dung thư kèm cảnh báo mềm (<c>WarningMessage</c>).
    /// </summary>
    [Fact]
    public async Task OpenImapMessageReturnsContentWithWarningWhenMarkingSeenFails()
    {
        var uid = new UniqueId(12345, 88);
        _inbox.GetMessageAsync(uid, Arg.Any<CancellationToken>())
            .Returns(_ => CreateMimeMessage("teacher@example.org", "Bài tập", "Nội dung quan trọng"));
        _inbox.StoreAsync(uid, Arg.Any<IStoreFlagsRequest>(), Arg.Any<CancellationToken>())
            .ThrowsAsync(new IOException("store failed"));

        var result = await _service.GetMessageDetailAsync(
            _credentials, ReceiveProtocol.Imap, MailMessageReference.ForImap(88, 12345));

        Assert.True(result.IsSuccess);
        Assert.True(result.HasWarning);
        Assert.False(result.Value!.MarkedAsRead);
        Assert.Equal("Nội dung quan trọng", result.Value.TextBody);
    }

    /// <summary>
    /// Xác nhận khi mã <c>UIDVALIDITY</c> trên máy chủ đã thay đổi thì từ chối mở thư để tránh mở nhầm thư khác.
    /// </summary>
    [Fact]
    public async Task OpenImapMessageFailsWhenUidValidityChanged()
    {
        _inbox.UidValidity.Returns(99999u);

        var result = await _service.GetMessageDetailAsync(
            _credentials, ReceiveProtocol.Imap, MailMessageReference.ForImap(77, 12345));

        Assert.False(result.IsSuccess);
        Assert.Contains("UIDVALIDITY", result.ErrorMessage);
        await _inbox.DidNotReceive().GetMessageAsync(Arg.Any<UniqueId>(), Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Đảm bảo thư đã bị xóa/di chuyển trên máy chủ được chuyển thành thông báo thân thiện nhắc nhấn Làm mới.
    /// </summary>
    [Fact]
    public async Task OpenImapMessageHandlesDeletedMessageGracefully()
    {
        var uid = new UniqueId(12345, 55);
        _inbox.GetMessageAsync(uid, Arg.Any<CancellationToken>())
            .ThrowsAsync(new MessageNotFoundException("gone"));

        var result = await _service.GetMessageDetailAsync(
            _credentials, ReceiveProtocol.Imap, MailMessageReference.ForImap(55, 12345));

        Assert.False(result.IsSuccess);
        Assert.Contains("Làm mới", result.ErrorMessage);
    }

    /// <summary>
    /// Kiểm tra mở thư POP3 tìm lại đúng chỉ số thư dựa trên chuỗi UIDL, đọc nội dung và ngắt kết nối.
    /// </summary>
    [Fact]
    public async Task OpenPop3MessageResolvesUidlAndDisconnects()
    {
        _pop3.GetMessageUidsAsync(Arg.Any<CancellationToken>())
            .Returns(["alpha", "beta", "gamma"]);
        _pop3.GetMessageAsync(1, Arg.Any<CancellationToken>())
            .Returns(_ => CreateMimeMessage("pop@example.org", "POP3 mail", "Nội dung POP3"));

        var result = await _service.GetMessageDetailAsync(
            _credentials, ReceiveProtocol.Pop3, MailMessageReference.ForPop3("beta"));

        Assert.True(result.IsSuccess);
        Assert.False(result.Value!.MarkedAsRead);
        Assert.Equal("POP3 mail", result.Value.Subject);
        Assert.Equal("Nội dung POP3", result.Value.TextBody);

        await _pop3.Received(1).GetMessageAsync(1, Arg.Any<CancellationToken>());
        await _pop3.Received(1).DisconnectAsync(true, Arg.Any<CancellationToken>());
        _pop3.Received(1).Dispose();
    }

    /// <summary>
    /// Xác nhận báo lỗi rõ ràng khi không còn tìm thấy UIDL tương ứng trên máy chủ POP3.
    /// </summary>
    [Fact]
    public async Task OpenPop3MessageFailsWhenUidlIsMissing()
    {
        _pop3.GetMessageUidsAsync(Arg.Any<CancellationToken>())
            .Returns(["alpha", "gamma"]);

        var result = await _service.GetMessageDetailAsync(
            _credentials, ReceiveProtocol.Pop3, MailMessageReference.ForPop3("missing-uid"));

        Assert.False(result.IsSuccess);
        Assert.Contains("POP3", result.ErrorMessage);
        await _pop3.DidNotReceive().GetMessageAsync(Arg.Any<int>(), Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Đảm bảo giới hạn tải thư nằm ngoài khoảng 1..200 bị từ chối ngay trước khi mở kết nối mạng.
    /// </summary>
    /// <param name="limit">Số lượng thư tối đa không hợp lệ cần kiểm thử.</param>
    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(201)]
    public async Task InvalidInboxLimitIsRejectedBeforeConnecting(int limit)
    {
        var result = await _service.GetInboxSummariesAsync(
            _credentials, ReceiveProtocol.Imap, onlyUnread: false, maxMessageCount: limit);

        Assert.False(result.IsSuccess);
        Assert.Empty(_imap.ReceivedCalls());
        Assert.Empty(_pop3.ReceivedCalls());
    }

    /// <summary>
    /// Xác nhận mọi trường hợp lệch giao thức (mở tham chiếu IMAP bằng POP3 hoặc ngược lại)
    /// hay UID/UIDVALIDITY bằng 0 đều bị chặn trước khi kết nối mạng.
    /// </summary>
    [Fact]
    public async Task ProtocolMismatchAndInvalidUidAreRejectedBeforeConnecting()
    {
        var imapInPop3 = await _service.GetMessageDetailAsync(
            _credentials, ReceiveProtocol.Pop3, MailMessageReference.ForImap(1, 10));
        var pop3InImap = await _service.GetMessageDetailAsync(
            _credentials, ReceiveProtocol.Imap, MailMessageReference.ForPop3("uid-1"));
        var zeroUid = await _service.GetMessageDetailAsync(
            _credentials, ReceiveProtocol.Imap, MailMessageReference.ForImap(0, 10));
        var zeroUidValidity = await _service.GetMessageDetailAsync(
            _credentials, ReceiveProtocol.Imap, MailMessageReference.ForImap(10, 0));

        Assert.False(imapInPop3.IsSuccess);
        Assert.False(pop3InImap.IsSuccess);
        Assert.False(zeroUid.IsSuccess);
        Assert.False(zeroUidValidity.IsSuccess);
        Assert.Empty(_imap.ReceivedCalls());
        Assert.Empty(_pop3.ReceivedCalls());
    }

    /// <summary>
    /// Đảm bảo tham chiếu thư sinh ra trong phiên đăng nhập A không thể đem sang mở ở phiên đăng nhập B.
    /// </summary>
    [Fact]
    public async Task SessionScopedReferenceCannotBeReusedInAnotherSession()
    {
        var sessionA = new MailSession(_credentials, ReceiveProtocol.Imap);
        var sessionB = new MailSession(_credentials, ReceiveProtocol.Imap);

        IList<UniqueId> uids = [new(12345, 50)];
        IList<IMessageSummary> fetched = [CreateImapSummary(50, "a@example.org", "Thư A", MessageFlags.None)];
        _inbox.SearchAsync(Arg.Any<SearchQuery>(), Arg.Any<CancellationToken>()).Returns(uids);
        _inbox.FetchAsync(Arg.Any<IList<UniqueId>>(), Arg.Any<IFetchRequest>(), Arg.Any<CancellationToken>())
            .Returns(fetched);

        var listResult = await _service.GetInboxSummariesAsync(sessionA, onlyUnread: false, maxMessageCount: 10);
        Assert.True(listResult.IsSuccess);
        var referenceFromA = Assert.Single(listResult.Value!).Reference;
        Assert.Equal(sessionA.Id, referenceFromA.SessionId);

        _imap.ClearReceivedCalls();

        var crossSessionResult = await _service.GetMessageDetailAsync(sessionB, referenceFromA);
        Assert.False(crossSessionResult.IsSuccess);
        Assert.Contains("phiên", crossSessionResult.ErrorMessage);
        Assert.Empty(_imap.ReceivedCalls());
    }

    /// <summary>
    /// Kiểm tra POP3 xử lý an toàn trường hợp UIDL có khoảng trắng thừa hai đầu
    /// và giới hạn đúng số lượng khi danh sách UID ngắn hơn <c>pop3.Count</c>.
    /// </summary>
    [Fact]
    public async Task Pop3HandlesWhitespacePaddedServerUidlAndClampsShortUidList()
    {
        _pop3.Count.Returns(5);
        _pop3.GetMessageUidsAsync(Arg.Any<CancellationToken>())
            .Returns([" uid-0 ", " uid-1 "]);
        _pop3.GetMessageAsync(1, Arg.Any<CancellationToken>())
            .Returns(_ => CreateMimeMessage("pop@example.org", "Thư 1", "Nội dung 1"));

        var listResult = await _service.GetInboxSummariesAsync(
            _credentials, ReceiveProtocol.Pop3, onlyUnread: false, maxMessageCount: 1);

        Assert.True(listResult.IsSuccess);
        var summary = Assert.Single(listResult.Value!);
        Assert.Equal("uid-1", summary.Reference.Pop3Uid);

        var detailResult = await _service.GetMessageDetailAsync(
            _credentials, ReceiveProtocol.Pop3, summary.Reference);

        Assert.True(detailResult.IsSuccess);
        Assert.Equal("Nội dung 1", detailResult.Value!.TextBody);
    }

    /// <summary>
    /// Xác nhận lỗi timeout nội bộ (khi người gọi không bấm hủy) được ánh xạ sang lời nhắc kiểm tra mục "Thư đã gửi".
    /// </summary>
    [Fact]
    public async Task InternalTimeoutCancellationIsMappedToFriendlyErrorWithoutThrowing()
    {
        _smtp.SendAsync(Arg.Any<ISendRequest>(), Arg.Any<CancellationToken>())
            .ThrowsAsync(new TaskCanceledException("socket timed out"));

        var result = await _service.SendAsync(
            _credentials,
            new MailDraft { Recipient = "reader@example.org", Body = "Hi" },
            CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Thư đã gửi", result.ErrorMessage);
    }

    /// <summary>
    /// Đảm bảo lỗi SMTP vượt quá giới hạn dung lượng thư trả về thông báo rõ ràng về dung lượng đính kèm.
    /// </summary>
    [Fact]
    public async Task SmtpMessageSizeRejectionReturnsClearAttachmentLimitError()
    {
        _smtp.SendAsync(Arg.Any<ISendRequest>(), Arg.Any<CancellationToken>())
            .ThrowsAsync(new SmtpCommandException(
                SmtpErrorCode.MessageNotAccepted,
                SmtpStatusCode.ExceededStorageAllocation,
                "5.2.3 message too large"));

        var result = await _service.SendAsync(
            _credentials,
            new MailDraft { Recipient = "reader@example.org", Body = "Big file" });

        Assert.False(result.IsSuccess);
        Assert.Contains("dung lượng", result.ErrorMessage);
    }

    /// <summary>
    /// Kiểm tra lưu tệp đính kèm ghi đúng toàn bộ byte tiếng Việt ra đĩa và báo lỗi khi đường dẫn rỗng hoặc thiếu thư mục.
    /// </summary>
    [Fact]
    public async Task SaveAttachmentWritesExactBytesAndHandlesBadPaths()
    {
        byte[] payload = Encoding.UTF8.GetBytes("Tệp đính kèm tiếng Việt");
        var attachment = new MailAttachment
        {
            FileName = "baocao.txt",
            ContentType = "text/plain",
            Content = payload
        };

        var tempDir = Directory.CreateTempSubdirectory();
        try
        {
            string destination = Path.Combine(tempDir.FullName, "baocao.txt");
            var ok = await _service.SaveAttachmentAsync(attachment, destination);
            var emptyPath = await _service.SaveAttachmentAsync(attachment, "   ");
            var missingDir = await _service.SaveAttachmentAsync(
                attachment, Path.Combine(tempDir.FullName, "khong-ton-tai", "file.txt"));

            Assert.True(ok.IsSuccess);
            Assert.Equal(payload, await File.ReadAllBytesAsync(destination));
            Assert.False(emptyPath.IsSuccess);
            Assert.False(missingDir.IsSuccess);
        }
        finally
        {
            tempDir.Delete(recursive: true);
        }
    }

    /// <summary>
    /// Xác nhận sau khi gọi <c>Dispose</c> trên SMTP client có gắn <c>ProtocolLogger</c>
    /// thì tệp log <c>smtp.log</c> được mở lại và xóa ngay lập tức (không rò rỉ file handle).
    /// </summary>
    [Fact]
    public void CreateLoggingSmtpClientDisposesProtocolLoggerAndReleasesLogFile()
    {
        var tempDir = Directory.CreateTempSubdirectory();
        try
        {
            string logPath = Path.Combine(tempDir.FullName, "smtp.log");
            using (var client = GmailTransport.CreateLoggingSmtpClient(logPath))
            {
                Assert.False(client.IsConnected);
            }

            // Phải mở lại và xóa được ngay sau khi Dispose SmtpClient (không rò rỉ file handle).
            using (var secondClient = GmailTransport.CreateLoggingSmtpClient(logPath))
            {
                Assert.False(secondClient.IsConnected);
            }

            Assert.True(File.Exists(logPath));
            File.Delete(logPath);
            Assert.False(File.Exists(logPath));
        }
        finally
        {
            if (tempDir.Exists)
            {
                tempDir.Delete(recursive: true);
            }
        }
    }

    /// <summary>
    /// Hàm hỗ trợ tạo nhanh đối tượng <see cref="IMessageSummary"/> giả lập cho các bài test IMAP.
    /// </summary>
    /// <param name="uid">UID của thư giả lập.</param>
    /// <param name="from">Chuỗi người gửi.</param>
    /// <param name="subject">Tiêu đề thư.</param>
    /// <param name="flags">Cờ trạng thái IMAP (ví dụ <c>Seen</c> hoặc <c>None</c>).</param>
    /// <returns>Đối tượng <see cref="IMessageSummary"/> giả lập bằng NSubstitute.</returns>
    private static IMessageSummary CreateImapSummary(uint uid, string from, string subject, MessageFlags flags)
    {
        var summary = Substitute.For<IMessageSummary>();
        var envelope = new Envelope
        {
            Subject = subject,
            Date = new DateTimeOffset(2026, 4, 15, 10, 30, 0, TimeSpan.FromHours(7))
        };
        envelope.From.Add(MailboxAddress.Parse(from));

        summary.UniqueId.Returns(new UniqueId(12345, uid));
        summary.Envelope.Returns(envelope);
        summary.Flags.Returns(flags);
        summary.Date.Returns(envelope.Date.Value);
        return summary;
    }

    /// <summary>
    /// Hàm hỗ trợ dựng một bức thư <see cref="MimeMessage"/> văn bản thuần nhỏ gọn dùng trong các bài test.
    /// </summary>
    /// <param name="from">Địa chỉ người gửi.</param>
    /// <param name="subject">Tiêu đề thư.</param>
    /// <param name="body">Nội dung văn bản thuần.</param>
    /// <returns>Đối tượng <see cref="MimeMessage"/> sẵn sàng sử dụng.</returns>
    private static MimeMessage CreateMimeMessage(string from, string subject, string body) => new()
    {
        From = { MailboxAddress.Parse(from) },
        To = { MailboxAddress.Parse("user@example.org") },
        Subject = subject,
        Date = new DateTimeOffset(2026, 4, 15, 12, 0, 0, TimeSpan.FromHours(7)),
        Body = new TextPart("plain") { Text = body }
    };
}
