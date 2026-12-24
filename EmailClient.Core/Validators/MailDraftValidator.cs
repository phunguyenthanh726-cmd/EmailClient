using EmailClient.Entities;
using MimeKit;

namespace EmailClient.Validators;

internal static class MailDraftValidator
{
    public static MailResult Validate(MailDraft draft)
    {
        if (string.IsNullOrWhiteSpace(draft.Recipient))
        {
            return MailResult.Failure("Vui lòng nhập người nhận.");
        }

        if (!MailboxAddress.TryParse(draft.Recipient, out var recipient)
            || !recipient.Address.Contains('@'))
        {
            return MailResult.Failure("Vui lòng nhập một địa chỉ người nhận hợp lệ.");
        }

        foreach (string path in draft.AttachmentPaths)
        {
            if (!File.Exists(path))
            {
                return MailResult.Failure($"Không tìm thấy tệp đính kèm “{Path.GetFileName(path)}”.");
            }
        }

        if (draft.InlineImagePath is null)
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
}
