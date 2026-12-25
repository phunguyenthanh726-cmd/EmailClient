using EmailClient.Entities;

namespace EmailClient.Validators;

/// <summary>
/// Kiểm tra các điều kiện an toàn cho yêu cầu tải danh sách hộp thư và mở chi tiết một thư.
/// </summary>
internal static class InboxRequestValidator
{
    /// <summary>Số lượng thư tối thiểu được phép tải trong một lần làm mới hộp thư.</summary>
    public const int MinMessageLimit = 1;

    /// <summary>Số lượng thư tối đa được phép tải trong một lần làm mới để tránh chậm ứng dụng.</summary>
    public const int MaxMessageLimit = 200;

    /// <summary>
    /// Kiểm tra giới hạn số thư cần tải có nằm trong khoảng an toàn từ
    /// <see cref="MinMessageLimit"/> đến <see cref="MaxMessageLimit"/> hay không.
    /// </summary>
    /// <param name="maxMessageCount">Số thư tối đa do người dùng chọn.</param>
    /// <returns><see cref="MailResult.Success"/> nếu hợp lệ; ngược lại là lỗi kèm khoảng giá trị đúng.</returns>
    public static MailResult ValidateLimit(int maxMessageCount)
    {
        // Cú pháp pattern matching `is < a or > b` tương đương `maxMessageCount < a || maxMessageCount > b`.
        return maxMessageCount is < MinMessageLimit or > MaxMessageLimit
            ? MailResult.Failure($"Số thư tải phải nằm trong khoảng từ {MinMessageLimit} đến {MaxMessageLimit}.")
            : MailResult.Success;
    }

    /// <summary>
    /// Kiểm tra tham chiếu thư trước khi mở kết nối mạng: phải khác <c>null</c>,
    /// đúng phiên đăng nhập hiện tại, đúng giao thức (IMAP/POP3) và có khóa định danh hợp lệ.
    /// </summary>
    /// <param name="activeProtocol">Giao thức nhận thư của phiên đang hoạt động.</param>
    /// <param name="reference">Khóa định danh thư mà người dùng vừa chọn để mở.</param>
    /// <param name="activeSessionId">Mã phiên đang đăng nhập (nếu cần khóa chặt theo phiên).</param>
    /// <returns><see cref="MailResult.Success"/> nếu mọi bất biến đều đúng; ngược lại là thông báo lỗi.</returns>
    public static MailResult ValidateReference(
        ReceiveProtocol activeProtocol,
        MailMessageReference? reference,
        Guid? activeSessionId = null)
    {
        // Không có thông tin định danh thì không thể biết phải tải thư nào.
        if (reference is null)
        {
            return MailResult.Failure("Không xác định được thư cần mở. Vui lòng nhấn Làm mới.");
        }

        // Chặn trường hợp thư còn sót từ phiên đăng nhập cũ bị mở trong phiên mới.
        if (activeSessionId.HasValue && reference.SessionId != activeSessionId.Value)
        {
            return MailResult.Failure("Thư đã chọn không thuộc phiên đăng nhập hiện tại. Vui lòng nhấn Làm mới.");
        }

        // Chặn trường hợp gửi tham chiếu POP3 sang hàm đọc IMAP (hoặc ngược lại).
        if (reference.Protocol != activeProtocol)
        {
            return MailResult.Failure("Thư đã chọn không thuộc giao thức của phiên hiện tại. Vui lòng nhấn Làm mới.");
        }

        // Theo đặc tả IMAP, cả UID lẫn UIDVALIDITY đều phải lớn hơn 0 mới hợp lệ.
        if (reference.Protocol == ReceiveProtocol.Imap)
        {
            if (reference.Imap is null || reference.Imap.Uid == 0 || reference.Imap.UidValidity == 0)
            {
                return MailResult.Failure("Mã định danh IMAP của thư không hợp lệ. Vui lòng nhấn Làm mới.");
            }

            return MailResult.Success;
        }

        // Với POP3, chuỗi UIDL bắt buộc phải có nội dung.
        return string.IsNullOrWhiteSpace(reference.Pop3Uid)
            ? MailResult.Failure("Mã định danh POP3 của thư không hợp lệ. Vui lòng nhấn Làm mới.")
            : MailResult.Success;
    }
}
