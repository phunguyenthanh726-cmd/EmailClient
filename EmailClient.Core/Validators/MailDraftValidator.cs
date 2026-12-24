using EmailClient.Entities;
using MimeKit;

namespace EmailClient.Validators;

internal static class MailDraftValidator
{
    public static MailResult Validate(MailDraft draft)
    {
        ArgumentNullException.ThrowIfNull(draft);

        if (string.IsNullOrWhiteSpace(draft.Recipient))
        {
            return MailResult.Failure("Vui lòng nhập người nhận.");
        }

        if (!MailboxAddress.TryParse(draft.Recipient, out var recipient)
            || !HasValidEmailStructure(recipient.Address))
        {
            return MailResult.Failure("Vui lòng nhập một địa chỉ người nhận hợp lệ.");
        }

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

        if (string.IsNullOrWhiteSpace(draft.InlineImagePath))
        {
            return MailResult.Success;
        }

        if (!draft.IsHtml)
        {
            return MailResult.Failure("Hãy bật chế độ HTML hoặc bỏ ảnh nội tuyến trước khi gửi.");
        }

        return File.Exists(draft.InlineImagePath)
            ? MailResult.Success
            : MailResult.Failure("Không tìm thấy ảnh nội tuyến. Vui lòng chọn lại ảnh.");
    }

    internal static bool HasValidEmailStructure(string address)
    {
        int atIndex = address.IndexOf('@');
        return atIndex > 0 && atIndex < address.Length - 1;
    }
}
