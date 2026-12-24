using EmailClient.Entities;
using MimeKit;

namespace EmailClient.Validators;

internal static class CredentialsValidator
{
    public static MailResult Validate(MailCredentials credentials)
    {
        ArgumentNullException.ThrowIfNull(credentials);

        if (string.IsNullOrWhiteSpace(credentials.Email))
        {
            return MailResult.Failure("Vui lòng nhập địa chỉ email.");
        }

        // Gmail cần tên đăng nhập là địa chỉ thuần, không bao gồm tên hiển thị.
        if (!MailboxAddress.TryParse(credentials.Email, out var mailbox)
            || !MailDraftValidator.HasValidEmailStructure(mailbox.Address)
            || mailbox.Address != credentials.Email)
        {
            return MailResult.Failure("Địa chỉ email đăng nhập không hợp lệ.");
        }

        if (string.IsNullOrWhiteSpace(credentials.AppPassword))
        {
            return MailResult.Failure("Vui lòng nhập mật khẩu ứng dụng.");
        }

        return MailResult.Success;
    }
}
