using System.Net.Sockets;
using EmailClient.Entities;
using EmailClient.Services;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Net.Smtp;
using MailKit.Security;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace EmailClient.Tests;

/// <summary>
/// Kiểm thử các luồng đăng nhập SMTP/IMAP, gửi thư, hủy thao tác và ánh xạ lỗi mạng của <see cref="EmailService"/>
/// bằng các đối tượng MailKit giả lập từ thư viện NSubstitute (chạy độc lập không cần Internet).
/// </summary>
public class EmailServiceTests
{
    private readonly MailCredentials _credentials = new("user@example.org", "test-only");
    private readonly MailDraft _draft = new() { Recipient = "reader@example.org", Body = "Xin chào" };
    private readonly ISmtpClient _smtp = Substitute.For<ISmtpClient>();
    private readonly IImapClient _imap = Substitute.For<IImapClient>();
    private readonly EmailService _service;

    /// <summary>
    /// Khởi tạo bộ giả lập SMTP/IMAP mặc định ở trạng thái đã kết nối và tiêm vào <see cref="EmailService"/>.
    /// </summary>
    public EmailServiceTests()
    {
        _smtp.IsConnected.Returns(true);
        _imap.IsConnected.Returns(true);
        _service = new EmailService(new GmailTransport(() => _smtp, () => _imap));
    }

    /// <summary>
    /// Xác nhận đăng nhập kiểm tra tuần tự cả SMTP rồi tới IMAP, không gửi thư nào,
    /// đồng thời ngắt kết nối và gọi <c>Dispose</c> cho từng client sau khi xong.
    /// </summary>
    [Fact]
    public async Task SignInChecksBothServersWithoutSendingAndReleasesEachClient()
    {
        var result = await _service.SignInAsync(_credentials);

        Assert.True(result.IsSuccess);
        Received.InOrder(() =>
        {
            _smtp.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
            _smtp.AuthenticateAsync(_credentials.Email, _credentials.AppPassword);
            _smtp.DisconnectAsync(true, Arg.Any<CancellationToken>());
            _smtp.Dispose();
            _imap.ConnectAsync("imap.gmail.com", 993, SecureSocketOptions.SslOnConnect);
            _imap.AuthenticateAsync(_credentials.Email, _credentials.AppPassword);
            _imap.DisconnectAsync(true, Arg.Any<CancellationToken>());
            _imap.Dispose();
        });
        await _smtp.DidNotReceive().SendAsync(Arg.Any<ISendRequest>());
    }

    /// <summary>
    /// Đảm bảo dữ liệu đầu vào không hợp lệ bị chặn ngay từ bước kiểm tra và không bao giờ mở kết nối mạng.
    /// </summary>
    [Fact]
    public async Task InvalidInputNeverOpensAConnection()
    {
        var login = await _service.SignInAsync(new MailCredentials("invalid", ""));
        var send = await _service.SendAsync(_credentials, new MailDraft { Recipient = "" });

        Assert.False(login.IsSuccess);
        Assert.False(send.IsSuccess);
        Assert.Empty(_smtp.ReceivedCalls());
        Assert.Empty(_imap.ReceivedCalls());
    }

    /// <summary>
    /// Xác nhận nếu SMTP xác thực thất bại thì bỏ qua bước kiểm tra IMAP, không lộ mật khẩu trong thông báo lỗi
    /// và vẫn giải phóng client SMTP.
    /// </summary>
    [Fact]
    public async Task FailedSmtpLoginSkipsImapAndDoesNotExposeServerDetails()
    {
        _smtp.AuthenticateAsync(_credentials.Email, _credentials.AppPassword)
            .ThrowsAsync(new AuthenticationException(_credentials.AppPassword));

        var result = await _service.SignInAsync(_credentials);

        Assert.False(result.IsSuccess);
        Assert.DoesNotContain(_credentials.AppPassword, result.ErrorMessage);
        await _smtp.Received(1).DisconnectAsync(true, Arg.Any<CancellationToken>());
        _smtp.Received(1).Dispose();
        Assert.Empty(_imap.ReceivedCalls());
    }

    /// <summary>
    /// Đảm bảo nếu SMTP thành công nhưng IMAP thất bại thì cả quá trình đăng nhập vẫn thất bại và client IMAP được giải phóng.
    /// </summary>
    [Fact]
    public async Task ImapFailureAfterSmtpSuccessStillFailsLoginAndReleasesImap()
    {
        _imap.AuthenticateAsync(_credentials.Email, _credentials.AppPassword)
            .ThrowsAsync(new ImapProtocolException("disconnected"));

        var result = await _service.SignInAsync(_credentials);

        Assert.False(result.IsSuccess);
        await _imap.Received(1).DisconnectAsync(true, Arg.Any<CancellationToken>());
        _imap.Received(1).Dispose();
    }

    /// <summary>
    /// Kiểm tra khi chưa kết nối được socket thì vẫn gọi <c>Dispose</c> mà không cố gửi lệnh <c>Disconnect</c>.
    /// </summary>
    [Fact]
    public async Task UnconnectedClientIsDisposedWithoutDisconnect()
    {
        _smtp.IsConnected.Returns(false);
        _smtp.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls)
            .ThrowsAsync(new SocketException());

        var result = await _service.SignInAsync(_credentials);

        Assert.False(result.IsSuccess);
        await _smtp.DidNotReceive().DisconnectAsync(Arg.Any<bool>(), Arg.Any<CancellationToken>());
        _smtp.Received(1).Dispose();
    }

    /// <summary>
    /// Xác nhận thao tác gửi thư chỉ dùng đúng một phiên SMTP (không đụng tới IMAP) rồi ngắt kết nối và giải phóng.
    /// </summary>
    [Fact]
    public async Task SendUsesOneAuthenticatedSmtpSessionAndNoImap()
    {
        string? recipient = null;
        _smtp.SendAsync(Arg.Any<ISendRequest>()).Returns(call =>
        {
            var mailbox = call.Arg<ISendRequest>().Message.To.Mailboxes.Single();
            recipient = mailbox.Address;
            return Task.FromResult(new SendResult("accepted", [mailbox], []));
        });

        var result = await _service.SendAsync(_credentials, _draft);

        Assert.True(result.IsSuccess);
        Assert.Equal(_draft.Recipient, recipient);
        Received.InOrder(() =>
        {
            _smtp.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
            _smtp.AuthenticateAsync(_credentials.Email, _credentials.AppPassword);
            _smtp.SendAsync(Arg.Any<ISendRequest>());
            _smtp.DisconnectAsync(true, Arg.Any<CancellationToken>());
            _smtp.Dispose();
        });
        await _smtp.Received(1).SendAsync(Arg.Any<ISendRequest>());
        Assert.Empty(_imap.ReceivedCalls());
    }

    /// <summary>
    /// Đảm bảo lỗi phát sinh trong lúc gửi lệnh QUIT/Disconnect không bao giờ ghi đè lên kết quả thật của bước gửi thư.
    /// </summary>
    /// <param name="sendFails">Kịch bản mô phỏng bước gửi thư thất bại (<c>true</c>) hoặc thành công (<c>false</c>).</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task DisconnectErrorsNeverOverwriteTheSendResult(bool sendFails)
    {
        if (sendFails)
        {
            _smtp.SendAsync(Arg.Any<ISendRequest>()).ThrowsAsync(new IOException("network"));
        }

        _smtp.DisconnectAsync(true, Arg.Any<CancellationToken>()).ThrowsAsync(new IOException("quit"));
        var result = await _service.SendAsync(_credentials, _draft);

        Assert.Equal(!sendFails, result.IsSuccess);
        _smtp.Received(1).Dispose();
    }

    /// <summary>
    /// Kiểm tra khi <see cref="CancellationToken"/> bị hủy giữa lúc xác thực thì phiên được đóng sạch
    /// bằng token chưa hủy và không thực hiện lệnh gửi thư.
    /// </summary>
    [Fact]
    public async Task CancellationDuringAuthenticationClosesTheSessionWithoutSending()
    {
        using var cancellation = new CancellationTokenSource();
        _smtp.AuthenticateAsync(_credentials.Email, _credentials.AppPassword, cancellation.Token)
            .Returns(_ =>
            {
                cancellation.Cancel();
                return Task.FromCanceled(cancellation.Token);
            });

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => _service.SendAsync(_credentials, _draft, cancellation.Token));

        await _smtp.DidNotReceive().SendAsync(Arg.Any<ISendRequest>(), Arg.Any<CancellationToken>());
        await _smtp.Received(1).DisconnectAsync(true, Arg.Is<CancellationToken>(token => !token.IsCancellationRequested));
        _smtp.Received(1).Dispose();
    }

    /// <summary>
    /// Xác nhận nếu token đã bị hủy trước khi gọi hàm thì ứng dụng không khởi tạo bất kỳ client mạng nào.
    /// </summary>
    [Fact]
    public async Task CancellationBeforeSignInOrSendCreatesNoClient()
    {
        int created = 0;
        var service = new EmailService(new GmailTransport(
            () => { created++; return _smtp; },
            () => { created++; return _imap; }));
        var token = new CancellationToken(canceled: true);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => service.SignInAsync(_credentials, token));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => service.SendAsync(_credentials, _draft, token));

        Assert.Equal(0, created);
    }

    /// <summary>
    /// Đảm bảo email người gửi sai định dạng bị chặn trước khi kết nối tới máy chủ SMTP.
    /// </summary>
    [Fact]
    public async Task InvalidSenderCannotReachSmtp()
    {
        var result = await _service.SendAsync(new MailCredentials("name", "test-only"), _draft);

        Assert.False(result.IsSuccess);
        Assert.Empty(_smtp.ReceivedCalls());
    }

    /// <summary>
    /// Xác nhận khi máy chủ SMTP từ chối người nhận thì trả về thông báo lỗi nhắc tới "người nhận" và không tự gửi lại.
    /// </summary>
    [Fact]
    public async Task RefusedRecipientReportsAUsefulErrorWithoutRetrying()
    {
        _smtp.SendAsync(Arg.Any<ISendRequest>()).ThrowsAsync(new SmtpCommandException(
            SmtpErrorCode.RecipientNotAccepted, SmtpStatusCode.MailboxUnavailable, "mailbox unavailable"));

        var result = await _service.SendAsync(_credentials, _draft);

        Assert.False(result.IsSuccess);
        Assert.Contains("người nhận", result.ErrorMessage);
        await _smtp.Received(1).SendAsync(Arg.Any<ISendRequest>());
        _smtp.Received(1).Dispose();
    }

    /// <summary>
    /// Đảm bảo <c>EmailService.CreateReplyContext</c> ủy quyền đúng sang <c>MailMessageFactory</c> theo chuẩn RFC 5322.
    /// </summary>
    [Fact]
    public void CreateReplyContextDelegatesToRfc5322Factory()
    {
        var detail = new MailDetail
        {
            Reference = MailMessageReference.ForImap(5, 100),
            From = "Giảng Viên <gv@uit.edu.vn>",
            Subject = "Bài tập Chương 5",
            MessageId = "<msg-5@uit.edu.vn>",
            References = ["msg-1@uit.edu.vn"]
        };

        var reply = _service.CreateReplyContext(detail);

        Assert.Equal("Giảng Viên <gv@uit.edu.vn>", reply.Recipient);
        Assert.Equal("Re: Bài tập Chương 5", reply.Subject);
        Assert.Equal("msg-5@uit.edu.vn", reply.InReplyTo);
        Assert.Equal(["msg-1@uit.edu.vn", "msg-5@uit.edu.vn"], reply.References);
    }

    /// <summary>
    /// Xác nhận <c>CreateReplyContext</c> ném <see cref="ArgumentNullException"/> nếu tham số chi tiết thư bằng <c>null</c>.
    /// </summary>
    [Fact]
    public void CreateReplyContextThrowsWhenDetailIsNull()
    {
        Assert.Throws<ArgumentNullException>(() => _service.CreateReplyContext(null!));
    }
}
