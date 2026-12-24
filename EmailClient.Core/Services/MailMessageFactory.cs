using EmailClient.Entities;
using EmailClient.Validators;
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

            if (draft.IsHtml && !string.IsNullOrWhiteSpace(draft.InlineImagePath))
            {
                var image = await body.LinkedResources.AddAsync(draft.InlineImagePath, cancellationToken);
                image.ContentId = MimeUtils.GenerateMessageId();
                body.HtmlBody = InsertInlineImageMarkup(body.HtmlBody ?? string.Empty, image.ContentId);
            }

            var message = new MimeMessage
            {
                From = { sender },
                To = { recipient },
                Subject = draft.Subject,
                Body = body.ToMessageBody()
            };

            ApplyReplyHeaders(message, draft);
            return message;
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

    /// <summary>Dựng ngữ cảnh trả lời chuẩn RFC 5322 (ưu tiên Reply-To, Re:, In-Reply-To, References).</summary>
    public static MailReplyContext CreateReplyContext(MailDetail original)
    {
        ArgumentNullException.ThrowIfNull(original);

        string recipient = ResolveReplyRecipient(original);
        string subject = BuildReplySubject(original.Subject);
        string? messageId = NormalizeMessageId(original.MessageId);

        List<string> references = [];
        foreach (string id in original.References ?? [])
        {
            string? normalized = NormalizeMessageId(id);
            if (normalized is not null && !references.Contains(normalized, StringComparer.Ordinal))
            {
                references.Add(normalized);
            }
        }

        if (messageId is not null && !references.Contains(messageId, StringComparer.Ordinal))
        {
            references.Add(messageId);
        }

        return new MailReplyContext
        {
            Recipient = recipient,
            Subject = subject,
            InReplyTo = messageId,
            References = references
        };
    }

    private static string InsertInlineImageMarkup(string htmlBody, string contentId)
    {
        string markup = $"<p><img src=\"cid:{contentId}\"></p>";
        int closingBodyIndex = htmlBody.LastIndexOf("</body>", StringComparison.OrdinalIgnoreCase);
        return closingBodyIndex >= 0
            ? htmlBody.Insert(closingBodyIndex, markup)
            : htmlBody + markup;
    }

    private static void ApplyReplyHeaders(MimeMessage message, MailDraft draft)
    {
        string? inReplyTo = NormalizeMessageId(draft.InReplyTo);
        if (inReplyTo is not null)
        {
            message.InReplyTo = inReplyTo;
        }

        foreach (string reference in draft.References ?? [])
        {
            string? normalized = NormalizeMessageId(reference);
            if (normalized is not null && !message.References.Contains(normalized))
            {
                message.References.Add(normalized);
            }
        }
    }

    private static string ResolveReplyRecipient(MailDetail original)
    {
        if (!string.IsNullOrWhiteSpace(original.ReplyToAddress))
        {
            string replyTo = ExtractFirstMailbox(original.ReplyToAddress);
            if (replyTo.Length > 0)
            {
                return replyTo;
            }
        }

        return string.IsNullOrWhiteSpace(original.From)
            ? string.Empty
            : ExtractFirstMailbox(original.From);
    }

    private static string ExtractFirstMailbox(string rawAddress)
    {
        string trimmed = rawAddress.Trim();
        if (InternetAddress.TryParse(trimmed, out var singleAddress))
        {
            if (singleAddress is GroupAddress group)
            {
                var groupMailbox = group.Members.Mailboxes.FirstOrDefault(
                    m => MailDraftValidator.HasValidEmailStructure(m.Address));
                return groupMailbox is null
                    ? string.Empty
                    : MailMessageParser.FormatMailboxForHeader(groupMailbox);
            }

            if (singleAddress is MailboxAddress parsedMailbox
                && MailDraftValidator.HasValidEmailStructure(parsedMailbox.Address))
            {
                return MailMessageParser.FormatMailboxForHeader(parsedMailbox);
            }
        }

        if (MailboxAddress.TryParse(trimmed, out var singleMailbox)
            && MailDraftValidator.HasValidEmailStructure(singleMailbox.Address))
        {
            return MailMessageParser.FormatMailboxForHeader(singleMailbox);
        }

        if (InternetAddressList.TryParse(trimmed, out var list))
        {
            var firstMailbox = list.Mailboxes.FirstOrDefault(
                m => MailDraftValidator.HasValidEmailStructure(m.Address));
            if (firstMailbox is not null)
            {
                return MailMessageParser.FormatMailboxForHeader(firstMailbox);
            }
        }

        return string.Empty;
    }

    private static string BuildReplySubject(string? subject)
    {
        string trimmed = subject?.Trim() ?? string.Empty;
        if (trimmed.Length == 0 || string.Equals(trimmed, MailMessageParser.EmptySubject, StringComparison.Ordinal))
        {
            return "Re:";
        }

        return trimmed.StartsWith("Re:", StringComparison.OrdinalIgnoreCase)
            ? trimmed
            : $"Re: {trimmed}";
    }

    private static string? NormalizeMessageId(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        string trimmed = value.Trim();
        if (trimmed.StartsWith('<') && trimmed.EndsWith('>') && trimmed.Length >= 2)
        {
            trimmed = trimmed[1..^1].Trim();
        }

        if (trimmed.Length == 0
            || trimmed.Any(ch => char.IsWhiteSpace(ch) || char.IsControl(ch) || ch is '<' or '>'))
        {
            return null;
        }

        return IsValidMimeMessageId(trimmed) ? trimmed : null;
    }

    private static bool IsValidMimeMessageId(string messageId)
    {
        try
        {
            // Kiểm tra đồng bộ với MimeKit để ApplyReplyHeaders không bao giờ ném ArgumentException khi gửi thư trả lời.
            _ = new MessageIdList { messageId };
            return true;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }
}
