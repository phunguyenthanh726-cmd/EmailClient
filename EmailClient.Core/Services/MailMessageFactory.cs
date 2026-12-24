using EmailClient.Entities;
using MimeKit;
using MimeKit.Utils;

namespace EmailClient.Services;

internal static class MailMessageFactory
{
    /// <summary>Tạo thư từ bản nháp đã kiểm tra. Bên gọi chịu trách nhiệm Dispose thư.</summary>
    public static async Task<MimeMessage> CreateAsync(
        string senderEmail, MailDraft draft, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var sender = MailboxAddress.Parse(senderEmail);
        var recipient = MailboxAddress.Parse(draft.Recipient);
        var body = draft.IsHtml
            ? new BodyBuilder { HtmlBody = draft.Body }
            : new BodyBuilder { TextBody = draft.Body };

        try
        {
            foreach (string path in draft.AttachmentPaths)
            {
                await body.Attachments.AddAsync(path, cancellationToken);
            }

            if (draft.IsHtml && draft.InlineImagePath is string imagePath)
            {
                var image = await body.LinkedResources.AddAsync(imagePath, cancellationToken);
                image.ContentId = MimeUtils.GenerateMessageId();
                body.HtmlBody += $"<p><img src=\"cid:{image.ContentId}\"></p>";
            }

            return new MimeMessage
            {
                From = { sender },
                To = { recipient },
                Subject = draft.Subject,
                Body = body.ToMessageBody()
            };
        }
        catch
        {
            // Nếu đọc tệp tiếp theo thất bại, chưa có MimeMessage để giải phóng các phần đã tạo.
            foreach (var part in body.Attachments.Concat(body.LinkedResources))
            {
                part.Dispose();
            }

            throw;
        }
    }
}
