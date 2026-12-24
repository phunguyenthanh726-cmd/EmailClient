using System.Net.Sockets;
using EmailClient.Entities;
using EmailClient.Validators;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace EmailClient.Services;

/// <summary>Kiểm tra dữ liệu và điều phối các thao tác thư, độc lập với WinForms.</summary>
public sealed class EmailService
{
    private readonly GmailTransport _transport;

    public EmailService() : this(new GmailTransport()) { }

    internal EmailService(GmailTransport transport) => _transport = transport;

    /// <summary>Chỉ đăng nhập thành công khi cả SMTP và IMAP chấp nhận thông tin xác thực.</summary>
    public Task<MailResult> SignInAsync(MailCredentials credentials, CancellationToken cancellationToken = default)
    {
        var validation = CredentialsValidator.Validate(credentials);
        if (!validation.IsSuccess)
        {
            return Task.FromResult(validation);
        }

        return ExecuteNetworkOperationAsync(() => _transport.VerifyCredentialsAsync(credentials, cancellationToken));
    }

    public async Task<MailResult> SendAsync(
        MailCredentials credentials, MailDraft draft, CancellationToken cancellationToken = default)
    {
        var login = CredentialsValidator.Validate(credentials);
        if (!login.IsSuccess)
        {
            return login;
        }

        var validation = MailDraftValidator.Validate(draft);
        if (!validation.IsSuccess)
        {
            return validation;
        }

        MimeMessage message;
        try
        {
            message = await MailMessageFactory.CreateAsync(credentials.Email, draft, cancellationToken);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return MailResult.Failure("Không thể đọc tệp đã chọn. Hãy kiểm tra tệp và quyền truy cập.");
        }

        using (message)
        {
            return await ExecuteNetworkOperationAsync(() => _transport.SendAsync(credentials, message, cancellationToken));
        }
    }

    private static async Task<MailResult> ExecuteNetworkOperationAsync(Func<Task> operation)
    {
        try
        {
            await operation();
            return MailResult.Success;
        }
        catch (AuthenticationException)
        {
            return MailResult.Failure("Xác thực thất bại. Hãy kiểm tra email và mật khẩu ứng dụng.");
        }
        catch (SslHandshakeException)
        {
            return MailResult.Failure("Không thể thiết lập kết nối bảo mật với Gmail.");
        }
        catch (SocketException)
        {
            return MailResult.Failure("Không thể kết nối với Gmail. Hãy kiểm tra kết nối mạng.");
        }
        catch (SmtpCommandException ex) when (ex.ErrorCode == SmtpErrorCode.RecipientNotAccepted)
        {
            return MailResult.Failure("Máy chủ từ chối người nhận. Hãy kiểm tra địa chỉ email.");
        }
        catch (CommandException)
        {
            return MailResult.Failure("Máy chủ từ chối yêu cầu. Hãy kiểm tra thông tin thư và tài khoản.");
        }
        catch (Exception ex) when (ex is IOException or ProtocolException or TimeoutException)
        {
            return MailResult.Failure("Kết nối bị gián đoạn. Nếu đang gửi, hãy kiểm tra Thư đã gửi trước khi thử lại.");
        }
    }
}
