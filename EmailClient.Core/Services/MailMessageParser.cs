using System.Text;
using EmailClient.Entities;
using EmailClient.Validators;
using MailKit;
using MimeKit;

namespace EmailClient.Services;

/// <summary>Chuyển đổi dữ liệu MailKit/MimeKit sang mô hình thuần của ứng dụng trước khi giải phóng tài nguyên.</summary>
internal static class MailMessageParser
{
    internal const string UnknownSender = "(Không rõ người gửi)";
    internal const string EmptySubject = "(Không có tiêu đề)";

    private static readonly char[] Rfc5322SpecialChars =
        ['(', ')', '<', '>', '@', ',', ';', ':', '\\', '"', '.', '[', ']'];

    public static MailSummary ToSummary(IMessageSummary imapSummary, uint uidValidity)
    {
        var envelope = imapSummary.Envelope;
        return new MailSummary
        {
            Reference = MailMessageReference.ForImap(imapSummary.UniqueId.Id, uidValidity),
            From = FormatAddresses(envelope?.From, UnknownSender),
            Subject = FormatSubject(envelope?.Subject),
            Date = envelope?.Date ?? imapSummary.InternalDate ?? imapSummary.Date,
            IsRead = imapSummary.Flags.HasValue
                ? imapSummary.Flags.Value.HasFlag(MessageFlags.Seen)
                : null
        };
    }

    public static MailSummary ToSummary(MimeMessage message, string pop3Uid)
    {
        return new MailSummary
        {
            Reference = MailMessageReference.ForPop3(pop3Uid),
            From = FormatAddresses(message.From, UnknownSender),
            Subject = FormatSubject(message.Subject),
            Date = message.Date,
            IsRead = null
        };
    }

    public static MailDetail ToDetail(MimeMessage message, MailMessageReference reference, bool markedAsRead)
    {
        var inlineImages = ExtractInlineImages(message);
        string? safeHtml = string.IsNullOrWhiteSpace(message.HtmlBody)
            ? null
            : HtmlMailSanitizer.Sanitize(message.HtmlBody, inlineImages);

        return new MailDetail
        {
            Reference = reference,
            From = FormatAddresses(message.From, UnknownSender),
            To = FormatAddresses(message.To, string.Empty),
            ReplyToAddress = ResolveReplyToAddress(message),
            Subject = FormatSubject(message.Subject),
            Date = message.Date,
            TextBody = message.TextBody,
            HtmlBody = safeHtml,
            MessageId = message.MessageId,
            References = message.References.ToArray(),
            Attachments = ExtractAttachments(message),
            MarkedAsRead = markedAsRead
        };
    }

    internal static string FormatMailboxForHeader(MailboxAddress mailbox)
    {
        if (string.IsNullOrWhiteSpace(mailbox.Name))
        {
            return mailbox.Address;
        }

        // Loại bỏ ký tự điều khiển (\r, \n, \t...) để địa chỉ luôn hiển thị sạch trên một dòng.
        string name = SanitizeDisplayName(mailbox.Name);
        if (name.Length == 0)
        {
            return mailbox.Address;
        }

        bool needsQuoting = name.IndexOfAny(Rfc5322SpecialChars) >= 0;

        string formatted = needsQuoting
            ? $"\"{name.Replace("\\", "\\\\").Replace("\"", "\\\"")}\" <{mailbox.Address}>"
            : $"{name} <{mailbox.Address}>";

        return MailboxAddress.TryParse(formatted, out var parsed)
            && string.Equals(parsed.Address, mailbox.Address, StringComparison.OrdinalIgnoreCase)
            ? formatted
            : mailbox.Address;
    }

    private static string ResolveReplyToAddress(MimeMessage message)
    {
        var replyMailbox = message.ReplyTo.Mailboxes.FirstOrDefault(IsUsableMailbox)
            ?? message.From.Mailboxes.FirstOrDefault(IsUsableMailbox);

        return replyMailbox is null ? string.Empty : FormatMailboxForHeader(replyMailbox);
    }

    private static bool IsUsableMailbox(MailboxAddress mailbox) =>
        MailDraftValidator.HasValidEmailStructure(mailbox.Address);

    private static string SanitizeDisplayName(string rawName)
    {
        var builder = new StringBuilder(rawName.Length);
        bool pendingSpace = false;

        foreach (char ch in rawName)
        {
            if (char.IsControl(ch) || char.IsWhiteSpace(ch))
            {
                if (builder.Length > 0)
                {
                    pendingSpace = true;
                }

                continue;
            }

            if (pendingSpace)
            {
                builder.Append(' ');
                pendingSpace = false;
            }

            builder.Append(ch);
        }

        return builder.ToString();
    }

    private static Dictionary<string, string> ExtractInlineImages(MimeMessage message)
    {
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (var part in message.BodyParts.OfType<MimePart>())
        {
            if (string.IsNullOrWhiteSpace(part.ContentId) || part.Content is null)
            {
                continue;
            }

            string mimeType = part.ContentType.MimeType;
            if (!HtmlMailSanitizer.IsSafeInlineImageType(mimeType))
            {
                continue;
            }

            string cid = HtmlMailSanitizer.NormalizeContentId(part.ContentId);
            if (cid.Length == 0 || result.ContainsKey(cid))
            {
                continue;
            }

            string normalizedMime = HtmlMailSanitizer.NormalizeInlineImageMimeType(mimeType);
            using var stream = new MemoryStream();
            part.Content.DecodeTo(stream);
            result[cid] = $"data:{normalizedMime};base64,{Convert.ToBase64String(stream.ToArray())}";
        }

        return result;
    }

    private static IReadOnlyList<MailAttachment> ExtractAttachments(MimeMessage message)
    {
        List<MailAttachment> attachments = [];
        int index = 0;

        foreach (var entity in message.Attachments)
        {
            index++;
            switch (entity)
            {
                case MimePart mimePart when mimePart.Content is not null:
                {
                    using var stream = new MemoryStream();
                    mimePart.Content.DecodeTo(stream);
                    string fileName = !string.IsNullOrWhiteSpace(mimePart.FileName)
                        ? mimePart.FileName
                        : $"tep-dinh-kem-{index}";
                    attachments.Add(new MailAttachment
                    {
                        FileName = fileName,
                        ContentType = mimePart.ContentType.MimeType,
                        Content = stream.ToArray()
                    });
                    break;
                }
                case MessagePart messagePart when messagePart.Message is not null:
                {
                    using var stream = new MemoryStream();
                    messagePart.Message.WriteTo(stream);
                    string fileName = !string.IsNullOrWhiteSpace(messagePart.ContentDisposition?.FileName)
                        ? messagePart.ContentDisposition.FileName
                        : $"thu-dinh-kem-{index}.eml";
                    attachments.Add(new MailAttachment
                    {
                        FileName = fileName,
                        ContentType = messagePart.ContentType.MimeType,
                        Content = stream.ToArray()
                    });
                    break;
                }
            }
        }

        return attachments;
    }

    private static string FormatAddresses(InternetAddressList? addresses, string fallback)
    {
        if (addresses is null || addresses.Count == 0)
        {
            return fallback;
        }

        var parts = addresses.Mailboxes
            .Select(mailbox => string.IsNullOrWhiteSpace(mailbox.Name)
                ? mailbox.Address
                : $"{mailbox.Name} <{mailbox.Address}>")
            .ToArray();

        return parts.Length > 0 ? string.Join(", ", parts) : addresses.ToString();
    }

    private static string FormatSubject(string? subject) =>
        string.IsNullOrWhiteSpace(subject) ? EmptySubject : subject.Trim();
}
