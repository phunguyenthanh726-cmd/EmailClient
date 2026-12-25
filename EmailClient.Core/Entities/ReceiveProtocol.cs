namespace EmailClient.Entities;

/// <summary>
/// Liệt kê hai giao thức nhận thư mà người dùng có thể chọn trước khi đăng nhập.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item><description><see cref="Imap"/> đồng bộ trạng thái hai chiều với máy chủ (lọc thư chưa đọc, đánh dấu đã đọc).</description></item>
/// <item><description><see cref="Pop3"/> chỉ tải thư về và không quản lý cờ đã đọc/chưa đọc trên máy chủ.</description></item>
/// </list>
/// </remarks>
public enum ReceiveProtocol
{
    /// <summary>Giao thức IMAP (cổng 993 SSL/TLS), hỗ trợ đồng bộ cờ đã đọc và tìm kiếm trên máy chủ.</summary>
    Imap,

    /// <summary>Giao thức POP3 (cổng 995 SSL/TLS), chỉ tải thư về theo danh sách định danh UIDL.</summary>
    Pop3
}
