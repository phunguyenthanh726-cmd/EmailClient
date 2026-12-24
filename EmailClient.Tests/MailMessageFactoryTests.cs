using System.Text;
using EmailClient.Entities;
using EmailClient.Services;
using MimeKit;

namespace EmailClient.Tests;

public class MailMessageFactoryTests
{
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

    [Fact]
    public void CreateReplyContextThrowsWhenOriginalIsNull()
    {
        Assert.Throws<ArgumentNullException>(() => MailMessageFactory.CreateReplyContext(null!));
    }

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

    private static async Task<MimeMessage> RoundTripAsync(MimeMessage message)
    {
        using var stream = new MemoryStream();
        await message.WriteToAsync(stream);
        stream.Position = 0;
        return await MimeMessage.LoadAsync(stream);
    }
}
