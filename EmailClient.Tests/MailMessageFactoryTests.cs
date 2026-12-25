using System.Text;
using EmailClient.Entities;
using EmailClient.Services;
using MimeKit;

namespace EmailClient.Tests;

/// <summary>
/// Kiểm thử việc đóng gói <see cref="MimeMessage"/> (tiếng Việt UTF-8/RFC 2047, tệp đính kèm, ảnh <c>cid:</c>)
/// và tạo ngữ cảnh trả lời chuẩn RFC 5322 bằng cách ghi ra luồng nhớ rồi đọc ngược lại bằng MimeKit thật.
/// </summary>
public class MailMessageFactoryTests
{
    /// <summary>
    /// Đảm bảo thư văn bản thuần cùng tên hiển thị và tiêu đề tiếng Việt giữ nguyên vẹn sau khi mã hóa/giải mã MIME.
    /// </summary>
    [Fact]
    public async Task PlainTextAndVietnameseHeadersSurviveSerialization()
    {
        var draft = new MailDraft
        {
            Recipient = "Ngọc Anh <recipient@example.org>",
            Subject = "Thử gửi thư tiếng Việt",
            Body = "Chào bạn! <b>Văn bản thường</b>"
        };

        using var message = await MailMessageFactory.CreateAsync("sender@example.org", draft);
        using var parsed = await RoundTripAsync(message);

        Assert.Equal("sender@example.org", Assert.Single(parsed.From.Mailboxes).Address);
        var recipient = Assert.Single(parsed.To.Mailboxes);
        Assert.Equal("Ngọc Anh", recipient.Name);
        Assert.Equal("recipient@example.org", recipient.Address);
        Assert.Equal(draft.Subject, parsed.Subject);
        Assert.Equal(draft.Body, message.TextBody);
        Assert.Equal(draft.Body + "\n", parsed.TextBody?.ReplaceLineEndings("\n"));
        Assert.Null(parsed.HtmlBody);
    }

    /// <summary>
    /// Đảm bảo tệp đính kèm thông thường nằm riêng trong <c>Attachments</c>,
    /// còn ảnh nội tuyến nằm trong <c>LinkedResources</c> có <c>ContentId</c> và không bị lẫn thành tệp đính kèm.
    /// </summary>
    [Fact]
    public async Task HtmlKeepsAttachmentsSeparateFromInlineImage()
    {
        var folder = Directory.CreateTempSubdirectory();
        try
        {
            string file = Path.Combine(folder.FullName, "ghi chú.txt");
            string image = Path.Combine(folder.FullName, "logo.png");
            byte[] content = Encoding.UTF8.GetBytes("Tài liệu tiếng Việt");
            await File.WriteAllBytesAsync(file, content);
            await File.WriteAllBytesAsync(image, [137, 80, 78, 71, 13, 10, 26, 10]);

            var draft = new MailDraft
            {
                Recipient = "reader@example.org",
                Body = "<p>Xin chào</p>",
                IsHtml = true,
                AttachmentPaths = [file],
                InlineImagePath = image
            };

            using var message = await MailMessageFactory.CreateAsync("sender@example.org", draft);
            using var parsed = await RoundTripAsync(message);

            var attachment = Assert.IsAssignableFrom<MimePart>(Assert.Single(parsed.Attachments));
            Assert.Equal(Path.GetFileName(file), attachment.FileName);
            using var stream = new MemoryStream();
            await attachment.Content!.DecodeToAsync(stream);
            Assert.Equal(content, stream.ToArray());

            var inline = Assert.Single(parsed.BodyParts.OfType<MimePart>(), part => part.FileName == "logo.png");
            Assert.False(inline.IsAttachment);
            Assert.NotEmpty(inline.ContentId!);
            Assert.Contains(draft.Body, parsed.HtmlBody);
            Assert.Contains($"cid:{inline.ContentId}", parsed.HtmlBody);
            Assert.Null(parsed.TextBody);
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }

    /// <summary>
    /// Xác nhận các header <c>In-Reply-To</c> và <c>References</c> giữ nguyên đúng giá trị sau round-trip MIME
    /// để Gmail gom đúng chuỗi hội thoại theo RFC 5322.
    /// </summary>
    [Fact]
    public async Task ReplyHeadersSurviveSerializationForRfc5322Threading()
    {
        var draft = new MailDraft
        {
            Recipient = "sender@example.org",
            Subject = "Re: Báo cáo tuần 5",
            Body = "Mình đã nhận được thư.",
            InReplyTo = "<msg-2@example.org>",
            References = ["msg-1@example.org", "<msg-2@example.org>"]
        };

        using var message = await MailMessageFactory.CreateAsync("me@example.org", draft);
        using var parsed = await RoundTripAsync(message);

        Assert.Equal("msg-2@example.org", parsed.InReplyTo);
        Assert.Equal(["msg-1@example.org", "msg-2@example.org"], parsed.References.ToArray());
    }

    /// <summary>
    /// Kiểm tra khi nội dung HTML là một tài liệu đầy đủ (<c>&lt;html&gt;&lt;body&gt;...&lt;/body&gt;&lt;/html&gt;</c>),
    /// thẻ ảnh <c>cid:</c> được chèn vào bên trong <c>&lt;body&gt;</c> và vẫn hiển thị sau bước làm sạch HTML.
    /// </summary>
    [Fact]
    public async Task FullHtmlDocumentKeepsInlineCidImageInsideBodyAfterSanitization()
    {
        var folder = Directory.CreateTempSubdirectory();
        try
        {
            string image = Path.Combine(folder.FullName, "photo.png");
            byte[] pngBytes = [137, 80, 78, 71, 13, 10, 26, 10];
            await File.WriteAllBytesAsync(image, pngBytes);

            var draft = new MailDraft
            {
                Recipient = "reader@example.org",
                Subject = "Full HTML",
                Body = "<!DOCTYPE html><html><body><h1>Xin chào</h1></body></html>",
                IsHtml = true,
                InlineImagePath = image
            };

            using var message = await MailMessageFactory.CreateAsync("sender@example.org", draft);
            using var parsed = await RoundTripAsync(message);
            var detail = MailMessageParser.ToDetail(parsed, MailMessageReference.ForImap(9, 100), markedAsRead: true);

            Assert.True(detail.HasHtml);
            Assert.Contains($"data:image/png;base64,{Convert.ToBase64String(pngBytes)}", detail.HtmlBody!);
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }

    /// <summary>
    /// Xác nhận các giá trị Message-ID rỗng hoặc chỉ chứa khoảng trắng bên trong ngoặc nhọn đều bị bỏ qua.
    /// </summary>
    [Fact]
    public async Task ReplyHeadersSkipWhitespaceOnlyAngleBracketIds()
    {
        var draft = new MailDraft
        {
            Recipient = "sender@example.org",
            Subject = "Re: Test",
            Body = "Nội dung",
            InReplyTo = "<   >",
            References = ["   ", "<>", "<  >", "msg-valid@example.org", "<msg-valid@example.org>"]
        };

        using var message = await MailMessageFactory.CreateAsync("me@example.org", draft);
        using var parsed = await RoundTripAsync(message);

        Assert.Null(parsed.InReplyTo);
        Assert.Equal(["msg-valid@example.org"], parsed.References.ToArray());
    }

    /// <summary>
    /// Đảm bảo <c>CreateReplyContext</c> ném <see cref="ArgumentNullException"/> khi truyền thư gốc bằng <c>null</c>.
    /// </summary>
    [Fact]
    public void CreateReplyContextThrowsWhenOriginalIsNull()
    {
        Assert.Throws<ArgumentNullException>(() => MailMessageFactory.CreateReplyContext(null!));
    }

    /// <summary>
    /// Xác nhận khi header <c>Reply-To</c> không hợp lệ thì hệ thống tự động quay về dùng địa chỉ <c>From</c>.
    /// </summary>
    [Fact]
    public void CreateReplyContextFallsBackToFromWhenReplyToIsInvalid()
    {
        var detail = new MailDetail
        {
            Reference = MailMessageReference.ForImap(11, 200),
            ReplyToAddress = "khong-phai-email",
            From = "Người Gửi <sender@example.org>",
            Subject = "Báo cáo"
        };

        var reply = MailMessageFactory.CreateReplyContext(detail);

        Assert.Equal("Người Gửi <sender@example.org>", reply.Recipient);
        Assert.Equal("Re: Báo cáo", reply.Subject);
    }

    /// <summary>
    /// Kiểm tra việc lấy địa chỉ hợp lệ đầu tiên từ danh sách nhiều địa chỉ <c>Reply-To</c>,
    /// đồng thời loại bỏ các Message-ID rỗng và trùng lặp.
    /// </summary>
    [Fact]
    public void CreateReplyContextExtractsFirstValidMailboxAndSanitizesBlankMessageIds()
    {
        var detail = new MailDetail
        {
            Reference = MailMessageReference.ForPop3("pop-7"),
            ReplyToAddress = "Nhóm 1 <first@example.org>, Nhóm 2 <second@example.org>",
            From = "fallback@example.org",
            Subject = "  Thông báo  ",
            MessageId = "<   >",
            References = ["", "<>", "<  >", "msg-1@example.org", "<msg-1@example.org>"]
        };

        var reply = MailMessageFactory.CreateReplyContext(detail);

        Assert.Equal("Nhóm 1 <first@example.org>", reply.Recipient);
        Assert.Equal("Re: Thông báo", reply.Subject);
        Assert.Null(reply.InReplyTo);
        Assert.Equal(["msg-1@example.org"], reply.References);
    }

    /// <summary>
    /// Xác nhận các giá trị <c>Reply-To</c> sai định dạng hoặc nhóm rỗng (như <c>undisclosed-recipients:;</c>)
    /// đều tự động dự phòng sang địa chỉ <c>From</c>.
    /// </summary>
    /// <param name="malformedReplyTo">Chuỗi Reply-To lỗi dùng để kiểm thử.</param>
    [Theory]
    [InlineData("invalid@")]
    [InlineData("@example.org")]
    [InlineData("not an email @ all")]
    [InlineData("undisclosed-recipients:;")]
    [InlineData("\"undisclosed@local\":;")]
    public void CreateReplyContextFallsBackToFromWhenReplyToIsMalformedOrEmptyGroup(string malformedReplyTo)
    {
        var detail = new MailDetail
        {
            Reference = MailMessageReference.ForImap(12, 200),
            ReplyToAddress = malformedReplyTo,
            From = "Người Gửi <valid@example.org>",
            Subject = "Thông báo"
        };

        var reply = MailMessageFactory.CreateReplyContext(detail);

        Assert.Equal("Người Gửi <valid@example.org>", reply.Recipient);
    }

    /// <summary>
    /// Kiểm tra trích xuất địa chỉ hợp lệ đầu tiên từ <c>GroupAddress</c>, danh sách hỗn hợp
    /// và trả về chuỗi rỗng khi không có địa chỉ nào sử dụng được.
    /// </summary>
    [Fact]
    public void CreateReplyContextExtractsFirstValidMailboxFromGroupAndListAndReturnsEmptyWhenNoneValid()
    {
        var groupDetail = new MailDetail
        {
            Reference = MailMessageReference.ForImap(13, 200),
            ReplyToAddress = "Team: Local <root>, Alice <alice@example.org>, Bob <bob@example.org>;",
            From = "fallback@example.org",
            Subject = "Test"
        };
        var listDetail = new MailDetail
        {
            Reference = MailMessageReference.ForImap(14, 200),
            ReplyToAddress = "Local <root>, Good <good@example.org>",
            From = "fallback@example.org",
            Subject = "Test"
        };
        var unparseableDetail = new MailDetail
        {
            Reference = MailMessageReference.ForImap(15, 200),
            ReplyToAddress = "not an email @ all",
            From = "(Không rõ người gửi)",
            Subject = "Test"
        };

        Assert.Equal("Alice <alice@example.org>", MailMessageFactory.CreateReplyContext(groupDetail).Recipient);
        Assert.Equal("Good <good@example.org>", MailMessageFactory.CreateReplyContext(listDetail).Recipient);
        Assert.Equal(string.Empty, MailMessageFactory.CreateReplyContext(unparseableDetail).Recipient);
    }

    /// <summary>
    /// Đảm bảo các Message-ID lỗi hoặc có chứa ký tự xuống dòng (nguy cơ header injection) đều bị loại bỏ
    /// ở cả <c>CreateReplyContext</c> lẫn <c>CreateAsync</c> mà không ném ngoại lệ.
    /// </summary>
    [Fact]
    public async Task MalformedMessageIdsAreSkippedInBothCreateReplyContextAndCreateAsync()
    {
        var detail = new MailDetail
        {
            Reference = MailMessageReference.ForImap(15, 200),
            From = "sender@example.org",
            Subject = "Broken Message-Id",
            MessageId = "<msg-1@example.org>\r\nX-Injected: bad",
            References = ["bad id with spaces", "<a@b> <c@d>", "foo<bar>@example.org", "<good-1@example.org>"]
        };

        var reply = MailMessageFactory.CreateReplyContext(detail);

        Assert.Null(reply.InReplyTo);
        Assert.Equal(["good-1@example.org"], reply.References);

        // Ngay cả khi bản nháp truyền trực tiếp InReplyTo/References lỗi, CreateAsync không được ném ArgumentException.
        var draft = new MailDraft
        {
            Recipient = "reader@example.org",
            Subject = "Re: Broken Message-Id",
            Body = "Nội dung",
            InReplyTo = "<msg-1@example.org>\r\nX-Injected: bad",
            References = ["bad id with spaces", "<good-1@example.org>"]
        };

        using var message = await MailMessageFactory.CreateAsync("me@example.org", draft);
        using var parsed = await RoundTripAsync(message);

        Assert.Null(parsed.InReplyTo);
        Assert.Equal(["good-1@example.org"], parsed.References.ToArray());
    }

    /// <summary>
    /// Hàm hỗ trợ mô phỏng gửi/nhận MIME: ghi <paramref name="message"/> ra <see cref="MemoryStream"/>
    /// rồi tải ngược lại bằng <see cref="MimeMessage.LoadAsync(Stream, CancellationToken)"/>.
    /// </summary>
    /// <param name="message">Bức thư MIME cần tuần tự hóa và đọc lại.</param>
    /// <returns>Đối tượng <see cref="MimeMessage"/> mới đã đọc lại từ dữ liệu nhị phân MIME.</returns>
    private static async Task<MimeMessage> RoundTripAsync(MimeMessage message)
    {
        using var stream = new MemoryStream();
        await message.WriteToAsync(stream);
        stream.Position = 0;
        return await MimeMessage.LoadAsync(stream);
    }
}
