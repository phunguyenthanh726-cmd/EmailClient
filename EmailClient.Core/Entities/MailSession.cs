namespace EmailClient.Entities;

/// <summary>
/// Đại diện cho một phiên đăng nhập Gmail đã xác thực thành công trên giao diện.
/// </summary>
/// <remarks>
/// Mỗi lần người dùng đăng nhập lại, hệ thống sinh một mã <see cref="Id"/> (<see cref="Guid"/>) hoàn toàn mới.
/// Mã này được gắn vào từng thư trong danh sách để chặn trường hợp mở nhầm thư còn sót lại từ phiên cũ
/// hoặc khi người dùng vừa đổi giao thức IMAP/POP3.
/// </remarks>
/// <param name="credentials">Thông tin xác thực đã kiểm tra hợp lệ của người dùng.</param>
/// <param name="protocol">Giao thức nhận thư (IMAP hoặc POP3) được cố định cho cả phiên này.</param>
public sealed class MailSession(MailCredentials credentials, ReceiveProtocol protocol)
{
    /// <summary>Mã định danh duy nhất được tạo ngẫu nhiên cho phiên đăng nhập này.</summary>
    public Guid Id { get; } = Guid.NewGuid();

    /// <summary>Thông tin tài khoản và mật khẩu ứng dụng gắn với phiên hiện tại.</summary>
    public MailCredentials Credentials { get; } = credentials;

    /// <summary>Giao thức nhận thư mà người dùng đã chọn khi bắt đầu phiên đăng nhập.</summary>
    public ReceiveProtocol Protocol { get; } = protocol;
}
