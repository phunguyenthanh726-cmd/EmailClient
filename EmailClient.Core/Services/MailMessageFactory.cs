using EmailClient.Entities;
using EmailClient.Validators;
using MimeKit;
using MimeKit.Utils;

namespace EmailClient.Services;

/// <summary>
/// Đóng gói bản nháp thành đối tượng <see cref="MimeMessage"/> chuẩn (hỗ trợ tiếng Việt UTF-8 / RFC 2047,
/// tệp đính kèm, ảnh nội tuyến <c>cid:</c>) và dựng ngữ cảnh trả lời chuẩn RFC 5322.
/// </summary>
internal static class MailMessageFactory
{
    /// <summary>
    /// Tạo đối tượng <see cref="MimeMessage"/> hoàn chỉnh từ bản nháp đã kiểm tra hợp lệ.
    /// </summary>
    /// <remarks>
    /// Bên gọi có trách nhiệm gọi <c>Dispose</c> (thường dùng khối <c>using</c>) trên đối tượng trả về
    /// để giải phóng luồng dữ liệu của các tệp đính kèm.
    /// </remarks>
    /// <param name="senderEmail">Địa chỉ email người gửi (sẽ đặt vào header From).</param>
    /// <param name="draft">Bản nháp chứa nội dung, tệp đính kèm, ảnh nội tuyến và thông tin trả lời.</param>
    /// <param name="cancellationToken">Tín hiệu hủy thao tác đọc tệp bất đồng bộ.</param>
    /// <returns>Đối tượng <see cref="MimeMessage"/> sẵn sàng gửi qua SMTP.</returns>
    public static async Task<MimeMessage> CreateAsync(
        string senderEmail, MailDraft draft, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var sender = MailboxAddress.Parse(senderEmail);
        var recipient = MailboxAddress.Parse(draft.Recipient);

        // Dùng BodyBuilder của MimeKit để tự động dựng cấu trúc MIME multipart đúng chuẩn.
        var body = draft.IsHtml
            ? new BodyBuilder { HtmlBody = draft.Body }
            : new BodyBuilder { TextBody = draft.Body };

        try
        {
            // Bước 1: Đọc và gắn toàn bộ tệp đính kèm thông thường.
            foreach (string path in draft.AttachmentPaths)
            {
                await body.Attachments.AddAsync(path, cancellationToken);
            }

            // Bước 2: Nếu gửi HTML có kèm ảnh nội tuyến, gắn vào LinkedResources (không phải Attachments)
            // và chèn thẻ <img> trỏ tới mã Content-ID vừa sinh.
            if (draft.IsHtml && !string.IsNullOrWhiteSpace(draft.InlineImagePath))
            {
                var image = await body.LinkedResources.AddAsync(draft.InlineImagePath, cancellationToken);
                image.ContentId = MimeUtils.GenerateMessageId();
                body.HtmlBody = InsertInlineImageMarkup(body.HtmlBody ?? string.Empty, image.ContentId);
            }

            // Bước 3: Ghép header và thân thư thành MimeMessage hoàn chỉnh.
            var message = new MimeMessage
            {
                From = { sender },
                To = { recipient },
                Subject = draft.Subject,
                Body = body.ToMessageBody()
            };

            // Bước 4: Gắn các header In-Reply-To và References nếu đây là thư trả lời.
            ApplyReplyHeaders(message, draft);
            return message;
        }
        catch
        {
            // Nếu đọc tệp thứ hai/thứ ba thất bại, MimeMessage chưa được tạo nên phải tự giải phóng
            // các phần tệp đã mở trước đó để tránh rò rỉ file handle / bộ nhớ.
            foreach (var part in body.Attachments.Concat(body.LinkedResources))
            {
                part.Dispose();
            }

            throw;
        }
    }

    /// <summary>
    /// Dựng ngữ cảnh trả lời chuẩn RFC 5322 (ưu tiên <c>Reply-To</c>, thêm tiền tố <c>Re:</c>,
    /// gán <c>In-Reply-To</c> và nối <c>Message-ID</c> vào <c>References</c>).
    /// </summary>
    /// <param name="original">Chi tiết bức thư gốc mà người dùng đang bấm Trả lời.</param>
    /// <returns>Đối tượng <see cref="MailReplyContext"/> dùng để điền sẵn lên form soạn thư.</returns>
    public static MailReplyContext CreateReplyContext(MailDetail original)
    {
        ArgumentNullException.ThrowIfNull(original);

        string recipient = ResolveReplyRecipient(original);
        string subject = BuildReplySubject(original.Subject);
        string? messageId = NormalizeMessageId(original.MessageId);

        // Sao chép danh sách References cũ và loại bỏ giá trị lỗi/trùng lặp nhưng vẫn giữ nguyên thứ tự hội thoại.
        List<string> references = [];
        foreach (string id in original.References ?? [])
        {
            string? normalized = NormalizeMessageId(id);
            if (normalized is not null && !references.Contains(normalized, StringComparer.Ordinal))
            {
                references.Add(normalized);
            }
        }

        // Theo chuẩn RFC 5322, Message-ID của thư gốc được nối vào cuối danh sách References.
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

    /// <summary>
    /// Chèn thẻ ảnh nội tuyến <c>cid:</c> vào ngay trước thẻ đóng <c>&lt;/body&gt;</c> (nếu có),
    /// hoặc nối vào cuối đoạn HTML nếu người dùng chỉ nhập một mảnh HTML đơn giản.
    /// </summary>
    /// <param name="htmlBody">Nội dung HTML hiện tại của thư.</param>
    /// <param name="contentId">Mã Content-ID đã gán cho ảnh trong <c>LinkedResources</c>.</param>
    /// <returns>Chuỗi HTML đã chứa thẻ ảnh nội tuyến.</returns>
    private static string InsertInlineImageMarkup(string htmlBody, string contentId)
    {
        string markup = $"<p><img src=\"cid:{contentId}\"></p>";
        int closingBodyIndex = htmlBody.LastIndexOf("</body>", StringComparison.OrdinalIgnoreCase);
        return closingBodyIndex >= 0
            ? htmlBody.Insert(closingBodyIndex, markup)
            : htmlBody + markup;
    }

    /// <summary>
    /// Ghi các header <c>In-Reply-To</c> và <c>References</c> đã chuẩn hóa vào bức thư trả lời.
    /// </summary>
    /// <param name="message">Bức thư MIME sắp gửi đi.</param>
    /// <param name="draft">Bản nháp có thể chứa thông tin hội thoại gốc.</param>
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

    /// <summary>
    /// Chọn địa chỉ người nhận khi trả lời: ưu tiên <c>Reply-To</c> trước, nếu thiếu hoặc không hợp lệ thì dùng <c>From</c>.
    /// </summary>
    /// <param name="original">Chi tiết bức thư gốc.</param>
    /// <returns>Một địa chỉ email hợp lệ (đã định dạng sạch) hoặc chuỗi rỗng nếu không tìm thấy.</returns>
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

    /// <summary>
    /// Trích xuất địa chỉ email hợp lệ đầu tiên từ chuỗi địa chỉ thô (hỗ trợ địa chỉ đơn, nhóm hoặc danh sách nhiều người).
    /// </summary>
    /// <param name="rawAddress">Chuỗi địa chỉ lấy từ header của thư gốc.</param>
    /// <returns>Địa chỉ đầu tiên hợp lệ đã định dạng chuẩn RFC 5322, hoặc chuỗi rỗng nếu không có.</returns>
    private static string ExtractFirstMailbox(string rawAddress)
    {
        string trimmed = rawAddress.Trim();

        // Trường hợp 1: Phân tích như một địa chỉ Internet (có thể là GroupAddress hoặc MailboxAddress).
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

        // Trường hợp 2: Thử phân tích trực tiếp như một MailboxAddress đơn.
        if (MailboxAddress.TryParse(trimmed, out var singleMailbox)
            && MailDraftValidator.HasValidEmailStructure(singleMailbox.Address))
        {
            return MailMessageParser.FormatMailboxForHeader(singleMailbox);
        }

        // Trường hợp 3: Chuỗi chứa nhiều địa chỉ cách nhau bằng dấu phẩy — lấy địa chỉ hợp lệ đầu tiên.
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

    /// <summary>
    /// Chuẩn hóa tiêu đề trả lời sao cho có tiền tố <c>Re:</c> nhưng không bị lặp thành <c>Re: Re:</c>.
    /// </summary>
    /// <param name="subject">Tiêu đề của bức thư gốc.</param>
    /// <returns>Tiêu đề trả lời gọn gàng (trả về <c>"Re:"</c> nếu thư gốc không có tiêu đề).</returns>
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

    /// <summary>
    /// Làm sạch một giá trị <c>Message-ID</c>: gỡ cặp ngoặc nhọn <c>&lt;...&gt;</c> bên ngoài và loại bỏ ID chứa ký tự điều khiển/injection.
    /// </summary>
    /// <param name="value">Chuỗi Message-ID thô đọc từ thư gốc hoặc bản nháp.</param>
    /// <returns>Chuỗi Message-ID sạch hợp lệ, hoặc <c>null</c> nếu rỗng/sai định dạng.</returns>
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

        // Chặn khoảng trắng, ký tự xuống dòng (\r, \n) hoặc ngoặc nhọn lồng nhau để tránh header injection.
        if (trimmed.Length == 0
            || trimmed.Any(ch => char.IsWhiteSpace(ch) || char.IsControl(ch) || ch is '<' or '>'))
        {
            return null;
        }

        return IsValidMimeMessageId(trimmed) ? trimmed : null;
    }

    /// <summary>
    /// Kiểm tra trước xem MimeKit có chấp nhận chuỗi <paramref name="messageId"/> hay không.
    /// </summary>
    /// <param name="messageId">Chuỗi Message-ID đã cắt bỏ ngoặc nhọn và khoảng trắng.</param>
    /// <returns><c>true</c> nếu hợp lệ để ghi vào header <c>References</c>/<c>In-Reply-To</c>.</returns>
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
