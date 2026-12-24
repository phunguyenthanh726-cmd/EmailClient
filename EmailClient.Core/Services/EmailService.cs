using System.Net.Sockets;
using EmailClient.Entities;
using EmailClient.Validators;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace EmailClient.Services;

/// <summary>Kiểm tra dữ liệu và điều phối mọi thao tác thư, hoàn toàn độc lập với WinForms.</summary>
public sealed class EmailService
{
    private readonly GmailTransport _transport;

    public EmailService() : this(new GmailTransport()) { }

    internal EmailService(GmailTransport transport) => _transport = transport;

    /// <summary>Chỉ đăng nhập thành công khi cả SMTP và IMAP chấp nhận xác thực.</summary>
    public Task<MailResult> SignInAsync(MailCredentials credentials, CancellationToken cancellationToken) =>
        SignInAsync(credentials, ReceiveProtocol.Imap, cancellationToken);

    /// <summary>Chỉ đăng nhập thành công khi cả SMTP và giao thức nhận đã chọn đều chấp nhận xác thực.</summary>
    public Task<MailResult> SignInAsync(
        MailCredentials credentials,
        ReceiveProtocol protocol = ReceiveProtocol.Imap,
        CancellationToken cancellationToken = default)
    {
        var validation = CredentialsValidator.Validate(credentials);
        if (!validation.IsSuccess)
        {
            return Task.FromResult(validation);
        }

        return ExecuteNetworkOperationAsync(
            () => _transport.VerifyCredentialsAsync(credentials, protocol, cancellationToken),
            isSendOperation: false,
            cancellationToken);
    }

    public async Task<MailResult> SendAsync(
        MailCredentials credentials,
        MailDraft draft,
        CancellationToken cancellationToken = default)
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
            return await ExecuteNetworkOperationAsync(
                () => _transport.SendAsync(credentials, message, cancellationToken),
                isSendOperation: true,
                cancellationToken);
        }
    }

    /// <summary>Tải danh sách thư gắn chặt với phiên hiện tại để khóa mọi tham chiếu thư theo đúng phiên.</summary>
    public Task<MailResult<IReadOnlyList<MailSummary>>> GetInboxSummariesAsync(
        MailSession session,
        bool onlyUnread,
        int maxMessageCount,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(session);
        return GetInboxSummariesCoreAsync(
            session.Credentials, session.Protocol, session.Id, onlyUnread, maxMessageCount, cancellationToken);
    }

    public Task<MailResult<IReadOnlyList<MailSummary>>> GetInboxSummariesAsync(
        MailCredentials credentials,
        ReceiveProtocol protocol,
        bool onlyUnread,
        int maxMessageCount,
        CancellationToken cancellationToken = default)
    {
        return GetInboxSummariesCoreAsync(
            credentials, protocol, sessionId: null, onlyUnread, maxMessageCount, cancellationToken);
    }

    /// <summary>Mở thư và kiểm tra chặt chẽ bất biến: đúng phiên, đúng giao thức và UID hợp lệ.</summary>
    public Task<MailResult<MailDetail>> GetMessageDetailAsync(
        MailSession session,
        MailMessageReference reference,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(session);
        return GetMessageDetailCoreAsync(
            session.Credentials, session.Protocol, session.Id, reference, cancellationToken);
    }

    public Task<MailResult<MailDetail>> GetMessageDetailAsync(
        MailCredentials credentials,
        ReceiveProtocol activeProtocol,
        MailMessageReference reference,
        CancellationToken cancellationToken = default)
    {
        return GetMessageDetailCoreAsync(
            credentials, activeProtocol, sessionId: null, reference, cancellationToken);
    }

    /// <summary>Tạo thông tin trả lời thư chuẩn RFC 5322 để Gmail gom đúng chuỗi hội thoại.</summary>
    public MailReplyContext CreateReplyContext(MailDetail original) =>
        MailMessageFactory.CreateReplyContext(original);

    public async Task<MailResult> SaveAttachmentAsync(
        MailAttachment attachment,
        string destinationPath,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(attachment);

        if (string.IsNullOrWhiteSpace(destinationPath))
        {
            return MailResult.Failure("Vui lòng chọn đường dẫn hợp lệ để lưu tệp đính kèm.");
        }

        try
        {
            string? directory = Path.GetDirectoryName(destinationPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                return MailResult.Failure("Thư mục lưu tệp không tồn tại.");
            }

            await File.WriteAllBytesAsync(destinationPath, attachment.Content, cancellationToken);
            return MailResult.Success;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException or PathTooLongException or ArgumentException)
        {
            return MailResult.Failure("Không thể lưu tệp đính kèm. Hãy kiểm tra đường dẫn và quyền ghi tệp.");
        }
    }

    private Task<MailResult<IReadOnlyList<MailSummary>>> GetInboxSummariesCoreAsync(
        MailCredentials credentials,
        ReceiveProtocol protocol,
        Guid? sessionId,
        bool onlyUnread,
        int maxMessageCount,
        CancellationToken cancellationToken)
    {
        var login = CredentialsValidator.Validate(credentials);
        if (!login.IsSuccess)
        {
            return Task.FromResult(MailResult<IReadOnlyList<MailSummary>>.Failure(login.ErrorMessage));
        }

        var limitCheck = InboxRequestValidator.ValidateLimit(maxMessageCount);
        if (!limitCheck.IsSuccess)
        {
            return Task.FromResult(MailResult<IReadOnlyList<MailSummary>>.Failure(limitCheck.ErrorMessage));
        }

        bool effectiveOnlyUnread = protocol == ReceiveProtocol.Imap && onlyUnread;
        return ExecuteNetworkQueryAsync(async () =>
        {
            var items = await _transport.GetInboxSummariesAsync(
                credentials, protocol, effectiveOnlyUnread, maxMessageCount, cancellationToken);

            if (sessionId.HasValue)
            {
                items = items
                    .Select(item => new MailSummary
                    {
                        Reference = item.Reference.WithSession(sessionId.Value),
                        From = item.From,
                        Subject = item.Subject,
                        Date = item.Date,
                        IsRead = item.IsRead
                    })
                    .ToList();
            }

            return MailResult<IReadOnlyList<MailSummary>>.Success(items);
        }, cancellationToken);
    }

    private Task<MailResult<MailDetail>> GetMessageDetailCoreAsync(
        MailCredentials credentials,
        ReceiveProtocol activeProtocol,
        Guid? sessionId,
        MailMessageReference reference,
        CancellationToken cancellationToken)
    {
        var login = CredentialsValidator.Validate(credentials);
        if (!login.IsSuccess)
        {
            return Task.FromResult(MailResult<MailDetail>.Failure(login.ErrorMessage));
        }

        var referenceCheck = InboxRequestValidator.ValidateReference(activeProtocol, reference, sessionId);
        if (!referenceCheck.IsSuccess)
        {
            return Task.FromResult(MailResult<MailDetail>.Failure(referenceCheck.ErrorMessage));
        }

        return ExecuteNetworkQueryAsync(async () =>
        {
            var (detail, warning) = await _transport.GetMessageDetailAsync(credentials, reference, cancellationToken);
            return MailResult<MailDetail>.Success(detail, warning);
        }, cancellationToken);
    }

    private static async Task<MailResult> ExecuteNetworkOperationAsync(
        Func<Task> operation,
        bool isSendOperation,
        CancellationToken cancellationToken)
    {
        try
        {
            await operation();
            return MailResult.Success;
        }
        catch (Exception ex) when (TryMapNetworkError(ex, isSendOperation, cancellationToken, out string errorMessage))
        {
            return MailResult.Failure(errorMessage);
        }
    }

    private static async Task<MailResult<T>> ExecuteNetworkQueryAsync<T>(
        Func<Task<MailResult<T>>> operation,
        CancellationToken cancellationToken)
    {
        try
        {
            return await operation();
        }
        catch (Exception ex) when (TryMapNetworkError(ex, isSendOperation: false, cancellationToken, out string errorMessage))
        {
            return MailResult<T>.Failure(errorMessage);
        }
    }

    private static bool TryMapNetworkError(
        Exception exception,
        bool isSendOperation,
        CancellationToken cancellationToken,
        out string errorMessage)
    {
        switch (exception)
        {
            case MailMessageNotFoundException notFound:
                errorMessage = notFound.Message;
                return true;
            case AuthenticationException:
                errorMessage = "Xác thực thất bại. Hãy kiểm tra email và mật khẩu ứng dụng (App Password).";
                return true;
            case SslHandshakeException:
                errorMessage = "Không thể thiết lập kết nối bảo mật với Gmail.";
                return true;
            case SocketException:
                errorMessage = "Không thể kết nối với Gmail. Hãy kiểm tra kết nối mạng.";
                return true;
            case SmtpCommandException ex when ex.ErrorCode == SmtpErrorCode.RecipientNotAccepted:
                errorMessage = "Máy chủ từ chối người nhận. Hãy kiểm tra địa chỉ email.";
                return true;
            case SmtpCommandException ex when ex.ErrorCode == SmtpErrorCode.MessageNotAccepted
                || ex.StatusCode == SmtpStatusCode.ExceededStorageAllocation:
                errorMessage = "Máy chủ từ chối nội dung thư (có thể vượt quá giới hạn dung lượng đính kèm).";
                return true;
            case MessageNotFoundException:
                errorMessage = "Không tìm thấy thư trên máy chủ. Vui lòng nhấn Làm mới.";
                return true;
            case CommandException:
                errorMessage = "Máy chủ từ chối yêu cầu. Hãy kiểm tra thông tin thư và tài khoản.";
                return true;
            case OperationCanceledException when !cancellationToken.IsCancellationRequested:
            case IOException or ProtocolException or TimeoutException:
                errorMessage = isSendOperation
                    ? "Kết nối bị gián đoạn. Nếu đang gửi, hãy kiểm tra Thư đã gửi trước khi thử lại."
                    : "Kết nối bị gián đoạn khi giao tiếp với Gmail. Vui lòng thử lại.";
                return true;
            default:
                errorMessage = string.Empty;
                return false;
        }
    }
}
