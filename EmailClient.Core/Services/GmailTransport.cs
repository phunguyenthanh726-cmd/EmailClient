using System.Diagnostics;
using System.Net.Sockets;
using EmailClient.Entities;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Net.Smtp;
using MimeKit;

namespace EmailClient.Services;

/// <summary>Mỗi thao tác tạo kết nối riêng và đóng kết nối trước khi trả về.</summary>
internal sealed class GmailTransport(Func<ISmtpClient> createSmtpClient, Func<IImapClient> createImapClient)
{
    public GmailTransport() : this(() => new SmtpClient(), () => new ImapClient()) { }

    public async Task VerifyCredentialsAsync(MailCredentials credentials, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        using (var smtp = createSmtpClient())
        {
            await RunAuthenticatedAsync(smtp, GmailServer.Smtp, credentials, cancellationToken);
        }

        cancellationToken.ThrowIfCancellationRequested();
        using var imap = createImapClient();
        await RunAuthenticatedAsync(imap, GmailServer.Imap, credentials, cancellationToken);
    }

    public async Task SendAsync(MailCredentials credentials, MimeMessage message, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        using var smtp = createSmtpClient();
        await RunAuthenticatedAsync(smtp, GmailServer.Smtp, credentials, cancellationToken,
            () => smtp.SendAsync(new SendRequest(message), cancellationToken));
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

        // Giới hạn thời gian chờ QUIT/LOGOUT. Lỗi lúc đóng không thay đổi kết quả gửi.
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
