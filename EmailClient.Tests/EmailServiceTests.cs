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

public class EmailServiceTests
{
    private readonly MailCredentials _credentials = new("user@example.org", "test-only");
    private readonly MailDraft _draft = new() { Recipient = "reader@example.org", Body = "Xin chào" };
    private readonly ISmtpClient _smtp = Substitute.For<ISmtpClient>();
    private readonly IImapClient _imap = Substitute.For<IImapClient>();
    private readonly EmailService _service;

    public EmailServiceTests()
    {
        _smtp.IsConnected.Returns(true);
        _imap.IsConnected.Returns(true);
        _service = new EmailService(new GmailTransport(() => _smtp, () => _imap));
    }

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

    [Fact]
    public async Task InvalidSenderCannotReachSmtp()
    {
        var result = await _service.SendAsync(new MailCredentials("name", "test-only"), _draft);

        Assert.False(result.IsSuccess);
        Assert.Empty(_smtp.ReceivedCalls());
    }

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

    [Fact]
    public void CreateReplyContextThrowsWhenDetailIsNull()
    {
        Assert.Throws<ArgumentNullException>(() => _service.CreateReplyContext(null!));
    }
}
