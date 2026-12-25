using EmailClient.Entities;
using MimeKit;

namespace EmailClient.Validators;

/// <summary>
/// Kiểm tra tính hợp lệ của thông tin đăng nhập trước khi mở kết nối mạng tới Gmail.
/// </summary>
internal static class CredentialsValidator
{
    /// <summary>
    /// Xác minh email đăng nhập và mật khẩu ứng dụng có đúng định dạng hay không.
    /// </summary>
    /// <param name="credentials">Đối tượng chứa email và mật khẩu ứng dụng người dùng vừa nhập.</param>
    /// <returns>
    /// <see cref="MailResult.Success"/> nếu hợp lệ; ngược lại là <see cref="MailResult.Failure"/>
    /// kèm thông báo tiếng Việt cụ thể để hiển thị trên giao diện.
    /// </returns>
    public static MailResult Validate(MailCredentials credentials)
    {
        ArgumentNullException.ThrowIfNull(credentials);

        // Bước 1: Không cho phép để trống địa chỉ email đăng nhập.
        if (string.IsNullOrWhiteSpace(credentials.Email))
        {
            return MailResult.Failure("Vui lòng nhập địa chỉ email.");
        }

        // Bước 2: Gmail cần tên đăng nhập là địa chỉ thuần (ví dụ user@gmail.com),
        // không được kèm tên hiển thị (ví dụ "Nguyễn A <user@gmail.com>") hay nhiều địa chỉ.
        if (!MailboxAddress.TryParse(credentials.Email, out var mailbox)
            || !MailDraftValidator.HasValidEmailStructure(mailbox.Address)
            || mailbox.Address != credentials.Email)
        {
            return MailResult.Failure("Địa chỉ email đăng nhập không hợp lệ.");
        }

        // Bước 3: Kiểm tra người dùng đã nhập mật khẩu ứng dụng (App Password).
        if (string.IsNullOrWhiteSpace(credentials.AppPassword))
        {
            return MailResult.Failure("Vui lòng nhập mật khẩu ứng dụng.");
        }

        return MailResult.Success;
    }
}
