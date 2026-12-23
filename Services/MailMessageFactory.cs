using MimeKit;
using EmailClient.Entities;
using MimeKit.Utils;
namespace EmailClient.Services
{

    /// <summary>
    /// Xây dựng cấu trúc MIME cho email 
    /// </summary>
    public class MailMessageFactory
    {
        public MimeMessage Create(
            MailConfig config,
            MailDraft draft)
        {
            MimeMessage message = new MimeMessage();
            MailboxAddress sender = MailboxAddress.Parse(config.Email);
            MailboxAddress recipient = MailboxAddress.Parse(draft.To);
            string subject = draft.Subject;
            BodyBuilder body = new BodyBuilder();
            if (draft.IsHtml)
            {
                body.HtmlBody = draft.Content;
            }
            else
            {
                body.TextBody = draft.Content;
            }
            message.From.Add(sender);
            message.To.Add(recipient);
            message.Subject = subject;
            foreach (string path in draft.AttachmentsPaths)
            {
                body.Attachments.Add(path);
            }
            if(draft.IsHtml && draft.InlineImagePath is string inlinePath)
            {
                MimeEntity image = body.LinkedResources.Add(inlinePath);
                image.ContentId = MimeUtils.GenerateMessageId();
                body.HtmlBody+=$"<p><img src=\"cid:{image.ContentId}\"></p>";
            }
            message.Body = body.ToMessageBody();
            return message;
        }
    }
}
