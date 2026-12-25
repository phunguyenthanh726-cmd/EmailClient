using EmailClient.Entities;
using MailKit.Security;

namespace EmailClient.Services;

/// <summary>
/// Gom tập trung các thông số máy chủ Gmail cố định (tên miền, cổng, chế độ mã hóa SSL/TLS)
/// để màn hình đăng nhập và tầng MailKit luôn dùng chung một nguồn dữ liệu duy nhất.
/// </summary>
/// <param name="Host">Địa chỉ máy chủ (ví dụ <c>smtp.gmail.com</c>).</param>
/// <param name="Port">Cổng TCP kết nối tới dịch vụ thư.</param>
/// <param name="Security">Cơ chế mã hóa TLS/SSL khi thiết lập kết nối với MailKit.</param>
public sealed record GmailServer(string Host, int Port, SecureSocketOptions Security)
{
    /// <summary>Cấu hình gửi thư SMTP: cổng 587 và nâng cấp mã hóa bằng <c>StartTls</c>.</summary>
    public static GmailServer Smtp { get; } = new("smtp.gmail.com", 587, SecureSocketOptions.StartTls);

    /// <summary>Cấu hình nhận thư IMAP: cổng 993 và mã hóa ngay từ khi mở socket (<c>SslOnConnect</c>).</summary>
    public static GmailServer Imap { get; } = new("imap.gmail.com", 993, SecureSocketOptions.SslOnConnect);

    /// <summary>Cấu hình nhận thư POP3: cổng 995 và mã hóa ngay từ khi mở socket (<c>SslOnConnect</c>).</summary>
    public static GmailServer Pop3 { get; } = new("pop.gmail.com", 995, SecureSocketOptions.SslOnConnect);

    /// <summary>
    /// Chọn thông số máy chủ nhận thư tương ứng với giao thức người dùng đã chọn.
    /// </summary>
    /// <param name="protocol">Giao thức nhận thư (IMAP hoặc POP3).</param>
    /// <returns><see cref="Pop3"/> nếu chọn POP3; ngược lại là <see cref="Imap"/>.</returns>
    public static GmailServer ForReceive(ReceiveProtocol protocol) =>
        protocol == ReceiveProtocol.Pop3 ? Pop3 : Imap;
}
