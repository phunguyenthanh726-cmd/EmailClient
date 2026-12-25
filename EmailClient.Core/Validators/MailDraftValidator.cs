using EmailClient.Entities;
using MimeKit;

namespace EmailClient.Validators;

/// <summary>
/// Kiểm tra toàn bộ dữ liệu bản nháp thư (người nhận, tệp đính kèm, ảnh nội tuyến) trước khi gửi.
/// </summary>
internal static class MailDraftValidator
{
    /// <summary>
    /// Xác minh bản nháp có đủ điều kiện để tạo <c>MimeMessage</c> và gửi qua SMTP hay không.
    /// </summary>
    /// <param name="draft">Bản nháp chứa thông tin người nhận, tiêu đề, nội dung và tệp đã chọn.</param>
    /// <returns><see cref="MailResult.Success"/> nếu bản nháp hợp lệ; ngược lại là lỗi cần sửa.</returns>
    public static MailResult Validate(MailDraft draft)
    {
        ArgumentNullException.ThrowIfNull(draft);

        // Bước 1: Phải có địa chỉ người nhận.
        if (string.IsNullOrWhiteSpace(draft.Recipient))
        {
            return MailResult.Failure("Vui lòng nhập người nhận.");
        }

        // Bước 2: Dùng MimeKit để phân tích chính xác 1 người nhận (cho phép kèm tên hiển thị).
        if (!MailboxAddress.TryParse(draft.Recipient, out var recipient)
            || !HasValidEmailStructure(recipient.Address))
        {
            return MailResult.Failure("Vui lòng nhập một địa chỉ người nhận hợp lệ.");
        }

        // Bước 3: Kiểm tra mọi đường dẫn tệp đính kèm đều hợp lệ và còn tồn tại trên ổ cứng.
        foreach (string path in draft.AttachmentPaths)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return MailResult.Failure("Đường dẫn tệp đính kèm không hợp lệ.");
            }

            if (!File.Exists(path))
            {
                return MailResult.Failure($"Không tìm thấy tệp đính kèm “{Path.GetFileName(path)}”.");
            }
        }

        // Nếu không chèn ảnh nội tuyến (cid:) thì dừng tại đây và coi như hợp lệ.
        if (string.IsNullOrWhiteSpace(draft.InlineImagePath))
        {
            return MailResult.Success;
        }

        // Bước 4: Ảnh nội tuyến dùng thẻ <img src="cid:..."> nên bắt buộc phải bật chế độ HTML.
        if (!draft.IsHtml)
        {
            return MailResult.Failure("Hãy bật chế độ HTML hoặc bỏ ảnh nội tuyến trước khi gửi.");
        }

        // Bước 5: Đảm bảo tệp ảnh nội tuyến vẫn còn tồn tại trên máy trước khi đọc.
        return File.Exists(draft.InlineImagePath)
            ? MailResult.Success
            : MailResult.Failure("Không tìm thấy ảnh nội tuyến. Vui lòng chọn lại ảnh.");
    }

    /// <summary>
    /// Kiểm tra cấu trúc email tối thiểu: phải có ký tự <c>@</c> nằm giữa phần tên và phần tên miền.
    /// </summary>
    /// <remarks>
    /// Hàm bổ sung cho <c>MailboxAddress.TryParse</c> vì MimeKit vốn chấp nhận cả địa chỉ cục bộ
    /// không có <c>@</c> (ví dụ <c>root</c>).
    /// </remarks>
    /// <param name="address">Chuỗi địa chỉ email thuần cần kiểm tra.</param>
    /// <returns><c>true</c> nếu có phần tên trước <c>@</c> và phần tên miền sau <c>@</c>.</returns>
    internal static bool HasValidEmailStructure(string address)
    {
        int atIndex = address.IndexOf('@');
        return atIndex > 0 && atIndex < address.Length - 1;
    }
}
