using System.Net.Sockets;
using EmailClient.Entities;
using EmailClient.Validators;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace EmailClient.Services;

/// <summary>
/// Lớp mặt tiền (Facade) duy nhất mà tầng giao diện WinForms gọi để thao tác với email.
/// </summary>
/// <remarks>
/// Chịu trách nhiệm kiểm tra dữ liệu đầu vào, giữ chặt bất biến theo phiên đăng nhập,
/// điều phối gọi xuống <see cref="GmailTransport"/>, và chuyển mọi lỗi kỹ thuật mạng
/// sang thông báo tiếng Việt dễ hiểu. Lớp này hoàn toàn độc lập với WinForms.
/// </remarks>
public sealed class EmailService
{
    /// <summary>Lớp vận chuyển thực hiện kết nối MailKit (SMTP, IMAP, POP3) thực tế.</summary>
    private readonly GmailTransport _transport;

    /// <summary>
    /// Khởi tạo dịch vụ email với lớp kết nối Gmail mặc định.
    /// </summary>
    public EmailService() : this(new GmailTransport()) { }

    /// <summary>
    /// Khởi tạo dịch vụ với <see cref="GmailTransport"/> tùy chỉnh (dùng trong Unit Test
    /// để truyền đối tượng giả lập thay vì kết nối tới máy chủ Gmail thật).
    /// </summary>
    /// <param name="transport">Đối tượng vận chuyển thư được tiêm vào (Dependency Injection).</param>
    internal EmailService(GmailTransport transport) => _transport = transport;

    /// <summary>
    /// Xác thực tài khoản Gmail bằng giao thức mặc định là IMAP (kiểm tra đồng thời cả SMTP và IMAP).
    /// </summary>
    /// <param name="credentials">Email và mật khẩu ứng dụng của người dùng.</param>
    /// <param name="cancellationToken">Tín hiệu cho phép hủy thao tác nếu người dùng đóng cửa sổ.</param>
    /// <returns><see cref="MailResult.Success"/> khi cả hai máy chủ đều chấp nhận đăng nhập.</returns>
    public Task<MailResult> SignInAsync(MailCredentials credentials, CancellationToken cancellationToken) =>
        SignInAsync(credentials, ReceiveProtocol.Imap, cancellationToken);

    /// <summary>
    /// Xác thực tài khoản Gmail; chỉ thành công khi cả SMTP và giao thức nhận đã chọn đều hợp lệ.
    /// </summary>
    /// <param name="credentials">Email và mật khẩu ứng dụng của người dùng.</param>
    /// <param name="protocol">Giao thức nhận thư cần kiểm tra (IMAP hoặc POP3).</param>
    /// <param name="cancellationToken">Tín hiệu hủy thao tác bất đồng bộ.</param>
    /// <returns><see cref="MailResult.Success"/> nếu xác thực thành công; ngược lại là lỗi tiếng Việt.</returns>
    public Task<MailResult> SignInAsync(
        MailCredentials credentials,
        ReceiveProtocol protocol = ReceiveProtocol.Imap,
        CancellationToken cancellationToken = default)
    {
        // Kiểm tra định dạng email và mật khẩu trước để không mở kết nối mạng thừa.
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

    /// <summary>
    /// Kiểm tra bản nháp, dựng đối tượng <see cref="MimeMessage"/> chuẩn và gửi thư qua SMTP.
    /// </summary>
    /// <param name="credentials">Thông tin tài khoản người gửi dùng để xác thực SMTP.</param>
    /// <param name="draft">Bản nháp chứa người nhận, tiêu đề, nội dung, tệp đính kèm và ảnh <c>cid:</c>.</param>
    /// <param name="cancellationToken">Tín hiệu hủy thao tác bất đồng bộ.</param>
    /// <returns><see cref="MailResult.Success"/> nếu máy chủ SMTP chấp nhận thư; ngược lại là lỗi mô tả nguyên nhân.</returns>
    public async Task<MailResult> SendAsync(
        MailCredentials credentials,
        MailDraft draft,
        CancellationToken cancellationToken = default)
    {
        // Bước 1: Kiểm tra tài khoản gửi hợp lệ.
        var login = CredentialsValidator.Validate(credentials);
        if (!login.IsSuccess)
        {
            return login;
        }

        // Bước 2: Kiểm tra người nhận, tệp đính kèm và ảnh nội tuyến.
        var validation = MailDraftValidator.Validate(draft);
        if (!validation.IsSuccess)
        {
            return validation;
        }

        // Bước 3: Đọc tệp từ đĩa và đóng gói thành bức thư chuẩn MIME.
        MimeMessage message;
        try
        {
            message = await MailMessageFactory.CreateAsync(credentials.Email, draft, cancellationToken);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return MailResult.Failure("Không thể đọc tệp đã chọn. Hãy kiểm tra tệp và quyền truy cập.");
        }

        // Bước 4: Dùng khối `using` để chắc chắn giải phóng tài nguyên bộ nhớ của message sau khi gửi xong.
        using (message)
        {
            return await ExecuteNetworkOperationAsync(
                () => _transport.SendAsync(credentials, message, cancellationToken),
                isSendOperation: true,
                cancellationToken);
        }
    }

    /// <summary>
    /// Tải danh sách thư tóm tắt trong hộp thư đến và gắn mã phiên <see cref="MailSession.Id"/>
    /// vào từng tham chiếu để chống mở nhầm thư từ phiên cũ.
    /// </summary>
    /// <param name="session">Phiên đăng nhập hiện tại.</param>
    /// <param name="onlyUnread">Chỉ lọc thư chưa đọc (chỉ có tác dụng với IMAP).</param>
    /// <param name="maxMessageCount">Số lượng thư mới nhất tối đa cần lấy (1..200).</param>
    /// <param name="cancellationToken">Tín hiệu hủy thao tác bất đồng bộ.</param>
    /// <returns>Kết quả chứa danh sách <see cref="MailSummary"/> đã sắp xếp mới nhất lên trước.</returns>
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

    /// <summary>
    /// Tải danh sách thư tóm tắt trực tiếp từ thông tin xác thực và giao thức (không gắn mã phiên).
    /// </summary>
    /// <param name="credentials">Thông tin xác thực tài khoản Gmail.</param>
    /// <param name="protocol">Giao thức nhận thư cần sử dụng (IMAP hoặc POP3).</param>
    /// <param name="onlyUnread">Chỉ lọc thư chưa đọc (tự động bỏ qua khi dùng POP3).</param>
    /// <param name="maxMessageCount">Số lượng thư mới nhất tối đa cần lấy (1..200).</param>
    /// <param name="cancellationToken">Tín hiệu hủy thao tác bất đồng bộ.</param>
    /// <returns>Kết quả chứa danh sách <see cref="MailSummary"/> từ hộp thư đến.</returns>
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

    /// <summary>
    /// Tải nội dung chi tiết của một thư, đồng thời xác minh thư thuộc đúng phiên đăng nhập,
    /// đúng giao thức và có khóa định danh hợp lệ.
    /// </summary>
    /// <param name="session">Phiên đăng nhập hiện tại.</param>
    /// <param name="reference">Khóa định danh của thư cần mở.</param>
    /// <param name="cancellationToken">Tín hiệu hủy thao tác bất đồng bộ.</param>
    /// <returns>
    /// Kết quả chứa <see cref="MailDetail"/> đã làm sạch an toàn (có thể kèm cảnh báo nhẹ
    /// nếu mở thư thành công nhưng chưa đánh dấu đã đọc được trên máy chủ IMAP).
    /// </returns>
    public Task<MailResult<MailDetail>> GetMessageDetailAsync(
        MailSession session,
        MailMessageReference reference,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(session);
        return GetMessageDetailCoreAsync(
            session.Credentials, session.Protocol, session.Id, reference, cancellationToken);
    }

    /// <summary>
    /// Tải nội dung chi tiết của một thư theo thông tin xác thực và giao thức đang dùng (không kiểm tra mã phiên).
    /// </summary>
    /// <param name="credentials">Thông tin xác thực tài khoản Gmail.</param>
    /// <param name="activeProtocol">Giao thức nhận thư đang kích hoạt.</param>
    /// <param name="reference">Khóa định danh của thư cần mở.</param>
    /// <param name="cancellationToken">Tín hiệu hủy thao tác bất đồng bộ.</param>
    /// <returns>Kết quả chứa <see cref="MailDetail"/> đã phân tích và làm sạch HTML.</returns>
    public Task<MailResult<MailDetail>> GetMessageDetailAsync(
        MailCredentials credentials,
        ReceiveProtocol activeProtocol,
        MailMessageReference reference,
        CancellationToken cancellationToken = default)
    {
        return GetMessageDetailCoreAsync(
            credentials, activeProtocol, sessionId: null, reference, cancellationToken);
    }

    /// <summary>
    /// Tạo dữ liệu điền sẵn cho form trả lời thư theo chuẩn RFC 5322 để Gmail gom đúng chuỗi hội thoại.
    /// </summary>
    /// <param name="original">Nội dung chi tiết của bức thư gốc người dùng muốn trả lời.</param>
    /// <returns>Đối tượng <see cref="MailReplyContext"/> chứa người nhận, tiêu đề <c>Re:</c>, <c>In-Reply-To</c> và <c>References</c>.</returns>
    public MailReplyContext CreateReplyContext(MailDetail original) =>
        MailMessageFactory.CreateReplyContext(original);

    /// <summary>
    /// Ghi mảng byte của một tệp đính kèm đã giải mã sẵn xuống đường dẫn trên ổ cứng.
    /// </summary>
    /// <param name="attachment">Tệp đính kèm đã tải xong trong bộ nhớ.</param>
    /// <param name="destinationPath">Đường dẫn tệp đích do người dùng chọn qua hộp thoại SaveFileDialog.</param>
    /// <param name="cancellationToken">Tín hiệu hủy thao tác ghi đĩa.</param>
    /// <returns><see cref="MailResult.Success"/> nếu ghi thành công; ngược lại là thông báo lỗi đường dẫn/quyền ghi.</returns>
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
            // Kiểm tra thư mục cha có tồn tại trước khi ghi tệp để báo lỗi rõ ràng.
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

    /// <summary>
    /// Logic dùng chung cho hai hàm nạp chồng <see cref="GetInboxSummariesAsync(MailSession, bool, int, CancellationToken)"/>
    /// và <see cref="GetInboxSummariesAsync(MailCredentials, ReceiveProtocol, bool, int, CancellationToken)"/>.
    /// </summary>
    /// <param name="credentials">Thông tin xác thực tài khoản Gmail.</param>
    /// <param name="protocol">Giao thức nhận thư (IMAP hoặc POP3).</param>
    /// <param name="sessionId">Mã phiên dùng để gắn nhãn từng thư (nếu có).</param>
    /// <param name="onlyUnread">Cờ yêu cầu chỉ lấy thư chưa đọc.</param>
    /// <param name="maxMessageCount">Số thư mới nhất tối đa muốn tải.</param>
    /// <param name="cancellationToken">Tín hiệu hủy thao tác bất đồng bộ.</param>
    /// <returns>Kết quả chứa danh sách tóm tắt thư.</returns>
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

        // POP3 không hỗ trợ cờ Seen nên chỉ bật bộ lọc chưa đọc khi đang dùng IMAP.
        bool effectiveOnlyUnread = protocol == ReceiveProtocol.Imap && onlyUnread;
        return ExecuteNetworkQueryAsync(async () =>
        {
            var items = await _transport.GetInboxSummariesAsync(
                credentials, protocol, effectiveOnlyUnread, maxMessageCount, cancellationToken);

            // Nếu đang gọi theo phiên làm việc, gắn SessionId vào mọi tham chiếu thư trả về.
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

    /// <summary>
    /// Logic dùng chung cho hai hàm nạp chồng tải chi tiết một bức thư.
    /// </summary>
    /// <param name="credentials">Thông tin xác thực tài khoản Gmail.</param>
    /// <param name="activeProtocol">Giao thức nhận thư đang hoạt động.</param>
    /// <param name="sessionId">Mã phiên hiện tại cần đối chiếu (nếu có).</param>
    /// <param name="reference">Tham chiếu định danh của thư cần tải.</param>
    /// <param name="cancellationToken">Tín hiệu hủy thao tác bất đồng bộ.</param>
    /// <returns>Kết quả chứa chi tiết thư và cảnh báo phụ (nếu có).</returns>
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

        // Kiểm tra chặt các bất biến trước khi mở kết nối mạng.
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

    /// <summary>
    /// Bọc một tác vụ mạng không trả về dữ liệu và chuyển đổi lỗi mạng sang <see cref="MailResult"/>.
    /// </summary>
    /// <param name="operation">Hàm bất đồng bộ thực thi thao tác mạng.</param>
    /// <param name="isSendOperation">Đánh dấu thao tác có phải là gửi thư SMTP hay không để chọn lời nhắn phù hợp khi đứt mạng.</param>
    /// <param name="cancellationToken">Tín hiệu hủy của người gọi (dùng để phân biệt hủy chủ động với lỗi timeout).</param>
    /// <returns><see cref="MailResult.Success"/> nếu hoàn tất; ngược lại là lỗi đã dịch sang tiếng Việt.</returns>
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

    /// <summary>
    /// Bọc một truy vấn mạng có trả về dữ liệu kiểu <typeparamref name="T"/> và dịch lỗi mạng sang tiếng Việt.
    /// </summary>
    /// <typeparam name="T">Kiểu dữ liệu nằm bên trong <see cref="MailResult{T}"/>.</typeparam>
    /// <param name="operation">Hàm bất đồng bộ thực thi truy vấn mạng.</param>
    /// <param name="cancellationToken">Tín hiệu hủy của người gọi.</param>
    /// <returns>Kết quả gốc nếu không có lỗi mạng; ngược lại là <see cref="MailResult{T}.Failure"/>.</returns>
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

    /// <summary>
    /// Ánh xạ các ngoại lệ kỹ thuật của MailKit/mạng sang thông báo tiếng Việt thân thiện với người dùng.
    /// </summary>
    /// <remarks>
    /// Trả về <c>false</c> với các ngoại lệ không phải lỗi mạng (ví dụ hủy chủ động của người dùng
    /// hoặc lỗi lập trình) để chúng tiếp tục nổi lên thay vì bị che giấu sai nguyên nhân.
    /// </remarks>
    /// <param name="exception">Ngoại lệ vừa xảy ra.</param>
    /// <param name="isSendOperation"><c>true</c> nếu đang gửi thư (để nhắc người dùng kiểm tra mục Thư đã gửi khi đứt mạng).</param>
    /// <param name="cancellationToken">Tín hiệu hủy từ người gọi để phân biệt timeout nội bộ với hủy chủ động.</param>
    /// <param name="errorMessage">Thông báo lỗi tiếng Việt đầu ra nếu ánh xạ thành công.</param>
    /// <returns><c>true</c> nếu đã nhận diện và ánh xạ được lỗi; ngược lại là <c>false</c>.</returns>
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
            // Nếu OperationCanceledException xảy ra khi người gọi KHÔNG bấm hủy thì đây là timeout nội bộ của socket.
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
