using System.Text;
using EmailClient.Entities;
using EmailClient.Validators;
using MailKit;
using MimeKit;

namespace EmailClient.Services;

/// <summary>
/// Chuyển đổi dữ liệu thô từ MailKit/MimeKit sang các mô hình dữ liệu thuần của ứng dụng
/// trước khi ngắt kết nối và giải phóng tài nguyên mạng.
/// </summary>
internal static class MailMessageParser
{
    /// <summary>Chuỗi hiển thị mặc định khi thư không có thông tin người gửi.</summary>
    internal const string UnknownSender = "(Không rõ người gửi)";

    /// <summary>Chuỗi hiển thị mặc định khi thư không có tiêu đề.</summary>
    internal const string EmptySubject = "(Không có tiêu đề)";

    /// <summary>Tập ký tự đặc biệt theo chuẩn RFC 5322 buộc phải bọc dấu ngoặc kép quanh tên hiển thị.</summary>
    private static readonly char[] Rfc5322SpecialChars =
        ['(', ')', '<', '>', '@', ',', ';', ':', '\\', '"', '.', '[', ']'];

    /// <summary>
    /// Chuyển thông tin tóm tắt của một thư IMAP (<see cref="IMessageSummary"/>) sang <see cref="MailSummary"/>.
    /// </summary>
    /// <param name="imapSummary">Dữ liệu siêu dữ liệu do lệnh IMAP FETCH trả về.</param>
    /// <param name="uidValidity">Mã <c>UIDVALIDITY</c> của thư mục hộp thư đến hiện tại.</param>
    /// <returns>Đối tượng <see cref="MailSummary"/> đã định dạng sẵn để hiển thị trên danh sách.</returns>
    public static MailSummary ToSummary(IMessageSummary imapSummary, uint uidValidity)
    {
        var envelope = imapSummary.Envelope;
        return new MailSummary
        {
            Reference = MailMessageReference.ForImap(imapSummary.UniqueId.Id, uidValidity),
            From = FormatAddresses(envelope?.From, UnknownSender),
            Subject = FormatSubject(envelope?.Subject),
            // Ưu tiên ngày gửi ghi trong Envelope; nếu thiếu thì lấy ngày máy chủ nhận (InternalDate).
            Date = envelope?.Date ?? imapSummary.InternalDate ?? imapSummary.Date,
            IsRead = imapSummary.Flags.HasValue
                ? imapSummary.Flags.Value.HasFlag(MessageFlags.Seen)
                : null
        };
    }

    /// <summary>
    /// Chuyển một bức thư POP3 (<see cref="MimeMessage"/>) sang <see cref="MailSummary"/>.
    /// </summary>
    /// <param name="message">Bức thư tải về từ máy chủ POP3.</param>
    /// <param name="pop3Uid">Chuỗi định danh UIDL của thư trên máy chủ POP3.</param>
    /// <returns>Đối tượng <see cref="MailSummary"/> với <c>IsRead = null</c> (vì POP3 không có cờ Seen).</returns>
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

    /// <summary>
    /// Giải mã toàn bộ nội dung thư sang <see cref="MailDetail"/> an toàn (đã tách ảnh nội tuyến,
    /// làm sạch HTML và sao chép sẵn dữ liệu tệp đính kèm vào bộ nhớ).
    /// </summary>
    /// <param name="message">Đối tượng MIME gốc nhận từ MailKit.</param>
    /// <param name="reference">Khóa định danh ổn định của thư.</param>
    /// <param name="markedAsRead">Trạng thái cho biết đã gắn cờ đã đọc lên máy chủ thành công hay chưa.</param>
    /// <returns>Đối tượng <see cref="MailDetail"/> sẵn sàng truyền lên cửa sổ đọc thư.</returns>
    public static MailDetail ToDetail(MimeMessage message, MailMessageReference reference, bool markedAsRead)
    {
        // Bước 1: Giải mã các ảnh nội tuyến cid: thành chuỗi data URI an toàn trước khi làm sạch HTML.
        var inlineImages = ExtractInlineImages(message);
        string? safeHtml = string.IsNullOrWhiteSpace(message.HtmlBody)
            ? null
            : HtmlMailSanitizer.Sanitize(message.HtmlBody, inlineImages);

        // Bước 2: Đóng gói mọi thông tin cần thiết sang MailDetail độc lập với MimeMessage.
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

    /// <summary>
    /// Định dạng một <see cref="MailboxAddress"/> theo chuẩn RFC 5322 để dùng an toàn trong ô người nhận khi trả lời.
    /// </summary>
    /// <remarks>
    /// Loại bỏ ký tự điều khiển trong tên hiển thị và tự động bọc dấu ngoặc kép nếu tên chứa ký tự đặc biệt
    /// (ví dụ dấu phẩy trong <c>"Doe, John" &lt;john@example.org&gt;</c>).
    /// </remarks>
    /// <param name="mailbox">Địa chỉ hộp thư cần định dạng.</param>
    /// <returns>Chuỗi địa chỉ hợp lệ dùng được cho cả hiển thị lẫn <c>MailboxAddress.Parse</c>.</returns>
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

        // Nếu tên chứa dấu phẩy, chấm, ngoặc... thì theo RFC 5322 phải bọc trong dấu ngoặc kép.
        bool needsQuoting = name.IndexOfAny(Rfc5322SpecialChars) >= 0;

        string formatted = needsQuoting
            ? $"\"{name.Replace("\\", "\\\\").Replace("\"", "\\\"")}\" <{mailbox.Address}>"
            : $"{name} <{mailbox.Address}>";

        // Kiểm chứng lại bằng chính MimeKit để chắc chắn kết quả cuối cùng phân tích ngược được chính xác.
        return MailboxAddress.TryParse(formatted, out var parsed)
            && string.Equals(parsed.Address, mailbox.Address, StringComparison.OrdinalIgnoreCase)
            ? formatted
            : mailbox.Address;
    }

    /// <summary>
    /// Chọn địa chỉ trả lời tốt nhất từ header <c>Reply-To</c>; nếu không có địa chỉ hợp lệ thì rơi về <c>From</c>.
    /// </summary>
    /// <param name="message">Bức thư MIME gốc.</param>
    /// <returns>Chuỗi địa chỉ đã định dạng chuẩn hoặc chuỗi rỗng nếu không có địa chỉ hợp lệ nào.</returns>
    private static string ResolveReplyToAddress(MimeMessage message)
    {
        var replyMailbox = message.ReplyTo.Mailboxes.FirstOrDefault(IsUsableMailbox)
            ?? message.From.Mailboxes.FirstOrDefault(IsUsableMailbox);

        return replyMailbox is null ? string.Empty : FormatMailboxForHeader(replyMailbox);
    }

    /// <summary>
    /// Kiểm tra một <see cref="MailboxAddress"/> có cấu trúc địa chỉ email hợp lệ (có ký tự <c>@</c> ở giữa) hay không.
    /// </summary>
    /// <param name="mailbox">Hộp thư cần kiểm tra.</param>
    /// <returns><c>true</c> nếu có thể dùng làm người nhận khi trả lời.</returns>
    private static bool IsUsableMailbox(MailboxAddress mailbox) =>
        MailDraftValidator.HasValidEmailStructure(mailbox.Address);

    /// <summary>
    /// Làm sạch tên hiển thị: bỏ ký tự điều khiển và gộp các khoảng trắng liên tiếp thành một dấu cách duy nhất.
    /// </summary>
    /// <param name="rawName">Tên hiển thị thô đọc từ header thư.</param>
    /// <returns>Tên hiển thị gọn gàng trên một dòng.</returns>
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

    /// <summary>
    /// Tìm và giải mã tất cả ảnh nội tuyến (có <c>Content-ID</c>) an toàn sang dạng <c>data:image/...;base64,...</c>.
    /// </summary>
    /// <remarks>
    /// Chỉ chấp nhận các định dạng ảnh điểm ảnh an toàn (PNG, JPEG, GIF, WEBP, BMP); bỏ qua SVG vì SVG có thể chứa script.
    /// </remarks>
    /// <param name="message">Bức thư MIME cần quét phần thân.</param>
    /// <returns>Từ điển ánh xạ Content-ID đã chuẩn hóa (không phân biệt hoa/thường) sang data URI.</returns>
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

            // Chuẩn hóa image/jpg thành image/jpeg để trình duyệt luôn nhận diện đúng.
            string normalizedMime = HtmlMailSanitizer.NormalizeInlineImageMimeType(mimeType);
            using var stream = new MemoryStream();
            part.Content.DecodeTo(stream);
            result[cid] = $"data:{normalizedMime};base64,{Convert.ToBase64String(stream.ToArray())}";
        }

        return result;
    }

    /// <summary>
    /// Giải mã toàn bộ tệp đính kèm (cả tệp thường <see cref="MimePart"/> lẫn thư đính kèm lồng <see cref="MessagePart"/> dạng <c>.eml</c>).
    /// </summary>
    /// <param name="message">Bức thư MIME cần lấy danh sách tệp đính kèm.</param>
    /// <returns>Danh sách <see cref="MailAttachment"/> đã sẵn sàng lưu xuống đĩa.</returns>
    private static IReadOnlyList<MailAttachment> ExtractAttachments(MimeMessage message)
    {
        List<MailAttachment> attachments = [];
        int index = 0;

        foreach (var entity in message.Attachments)
        {
            index++;
            switch (entity)
            {
                // Trường hợp tệp đính kèm thông thường (PDF, TXT, PNG, DOCX...).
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
                // Trường hợp người gửi đính kèm một bức thư email khác (message/rfc822 -> lưu thành .eml).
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

    /// <summary>
    /// Ghép danh sách địa chỉ người gửi/người nhận thành chuỗi dễ đọc cho giao diện.
    /// </summary>
    /// <param name="addresses">Danh sách địa chỉ Internet từ MimeKit.</param>
    /// <param name="fallback">Chuỗi thay thế khi danh sách rỗng hoặc bằng <c>null</c>.</param>
    /// <returns>Chuỗi địa chỉ cách nhau bởi dấu phẩy.</returns>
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

    /// <summary>
    /// Chuẩn hóa tiêu đề thư, trả về <see cref="EmptySubject"/> nếu tiêu đề rỗng.
    /// </summary>
    /// <param name="subject">Tiêu đề gốc của thư.</param>
    /// <returns>Tiêu đề đã cắt khoảng trắng hai đầu hoặc chuỗi mặc định.</returns>
    private static string FormatSubject(string? subject) =>
        string.IsNullOrWhiteSpace(subject) ? EmptySubject : subject.Trim();
}
