namespace EmailClient.Services;

/// <summary>
/// Ngoại lệ nghiệp vụ nội bộ dùng để báo hiệu thư không còn tồn tại trên máy chủ
/// (bị xóa/di chuyển) hoặc mã <c>UIDVALIDITY</c> của thư mục IMAP đã thay đổi.
/// </summary>
/// <param name="message">Thông báo lỗi tiếng Việt sẵn sàng hiển thị trực tiếp cho người dùng.</param>
internal sealed class MailMessageNotFoundException(string message) : Exception(message);
