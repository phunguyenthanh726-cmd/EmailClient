using System.Text;
using EmailClient.Entities;
using EmailClient.Services;
using MimeKit;

namespace EmailClient.Tests;

public class MailMessageParserTests
{
    [Fact]
    public void ParsesHtmlMessageWithInlineCidImageAndAttachments()
    {
        byte[] pngBytes = [137, 80, 78, 71, 13, 10, 26, 10];
        byte[] textAttachmentBytes = Encoding.UTF8.GetBytes("Báo cáo Lab 5");

        var builder = new BodyBuilder
        {
            TextBody = "Bản thuần",
            HtmlBody = "<p>Ảnh nhúng:</p><img src=\"cid:img-1@example.org\" /><script>alert(1)</script>"
        };

        var inlinePart = new MimePart("image", "png")
        {
            Content = new MimeContent(new MemoryStream(pngBytes)),
            ContentId = "img-1@example.org",
            ContentDisposition = new ContentDisposition(ContentDisposition.Inline),
            FileName = "logo.png"
        };
        builder.LinkedResources.Add(inlinePart);

        var fileAttachment = new MimePart("text", "plain")
        {
            Content = new MimeContent(new MemoryStream(textAttachmentBytes)),
            ContentDisposition = new ContentDisposition(ContentDisposition.Attachment),
            FileName = "báo cáo.txt"
        };
        builder.Attachments.Add(fileAttachment);

        using var embedded = new MimeMessage
        {
            From = { new MailboxAddress("Inner", "inner@example.org") },
            Subject = "Embedded"
        };
        embedded.Body = new TextPart("plain") { Text = "Inner body" };
        builder.Attachments.Add(new MessagePart
        {
            Message = embedded,
            ContentDisposition = new ContentDisposition(ContentDisposition.Attachment)
        });

        using var message = new MimeMessage
        {
            From = { new MailboxAddress("Trần Minh", "minh@example.org") },
            ReplyTo = { new MailboxAddress("Hỗ trợ", "support@example.org") },
            To = { new MailboxAddress("Sinh Viên", "sv@example.org") },
            Subject = "Thư thử nghiệm",
            MessageId = "msg-42@example.org",
            Body = builder.ToMessageBody()
        };
        message.References.Add("msg-1@example.org");

        var reference = MailMessageReference.ForImap(42, 999);
        var detail = MailMessageParser.ToDetail(message, reference, markedAsRead: true);

        Assert.Equal("Trần Minh <minh@example.org>", detail.From);
        Assert.Equal("Sinh Viên <sv@example.org>", detail.To);
        Assert.Equal("Hỗ trợ <support@example.org>", detail.ReplyToAddress);
        Assert.Equal("Thư thử nghiệm", detail.Subject);
        Assert.Equal("Bản thuần", detail.TextBody);
        Assert.True(detail.HasHtml);
        Assert.True(detail.MarkedAsRead);
        Assert.Contains($"data:image/png;base64,{Convert.ToBase64String(pngBytes)}", detail.HtmlBody);
        Assert.DoesNotContain("<script", detail.HtmlBody, StringComparison.OrdinalIgnoreCase);

        Assert.Equal(2, detail.Attachments.Count);
        Assert.Equal("báo cáo.txt", detail.Attachments[0].FileName);
        Assert.Equal(textAttachmentBytes, detail.Attachments[0].Content);
        Assert.EndsWith(".eml", detail.Attachments[1].FileName);
        Assert.NotEmpty(detail.Attachments[1].Content);
    }

    [Fact]
    public void ProvidesReadableFallbacksWhenSenderAndSubjectAreEmpty()
    {
        using var message = new MimeMessage { Body = new TextPart("plain") { Text = "Nội dung" } };

        var summary = MailMessageParser.ToSummary(message, "uidl-01");
        var detail = MailMessageParser.ToDetail(message, summary.Reference, markedAsRead: false);

        Assert.Equal("(Không rõ người gửi)", summary.From);
        Assert.Equal("(Không có tiêu đề)", summary.Subject);
        Assert.Null(summary.IsRead);
        Assert.Equal(ReceiveProtocol.Pop3, summary.Reference.Protocol);
        Assert.Equal("uidl-01", summary.Reference.Pop3Uid);
        Assert.False(detail.HasHtml);
        Assert.Equal("Nội dung", detail.TextBody);
    }

    [Theory]
    [InlineData("Chào bạn", "Re: Chào bạn")]
    [InlineData("Re: Chào bạn", "Re: Chào bạn")]
    [InlineData("RE: Chào bạn", "RE: Chào bạn")]
    [InlineData("   ", "Re:")]
    public void ReplyContextFollowsRfc5322Rules(string originalSubject, string expectedSubject)
    {
        var detail = new MailDetail
        {
            Reference = MailMessageReference.ForImap(7, 100),
            From = "Người Gửi <sender@example.org>",
            ReplyToAddress = "Trả Lời <reply@example.org>",
            Subject = originalSubject,
            MessageId = "<msg-3@example.org>",
            References = ["msg-1@example.org", "<msg-2@example.org>", "msg-3@example.org"]
        };

        var reply = MailMessageFactory.CreateReplyContext(detail);

        Assert.Equal("Trả Lời <reply@example.org>", reply.Recipient);
        Assert.Equal(expectedSubject, reply.Subject);
        Assert.Equal("msg-3@example.org", reply.InReplyTo);
        Assert.Equal(["msg-1@example.org", "msg-2@example.org", "msg-3@example.org"], reply.References);
    }

    [Fact]
    public void ReplyContextFallsBackToFromAndAppendsMessageIdToReferences()
    {
        var detail = new MailDetail
        {
            Reference = MailMessageReference.ForPop3("pop-1"),
            From = "sender@example.org",
            ReplyToAddress = "",
            Subject = "Hỏi bài",
            MessageId = "msg-2@example.org",
            References = ["msg-1@example.org"]
        };

        var reply = MailMessageFactory.CreateReplyContext(detail);

        Assert.Equal("sender@example.org", reply.Recipient);
        Assert.Equal("Re: Hỏi bài", reply.Subject);
        Assert.Equal("msg-2@example.org", reply.InReplyTo);
        Assert.Equal(["msg-1@example.org", "msg-2@example.org"], reply.References);
    }

    [Fact]
    public void RejectsUnsafeSvgInlineCidResources()
    {
        byte[] svgBytes = Encoding.UTF8.GetBytes("<svg xmlns=\"http://www.w3.org/2000/svg\"><script>alert(1)</script></svg>");
        var builder = new BodyBuilder
        {
            HtmlBody = "<p>Test</p><img src=\"cid:svg-1@example.org\" />"
        };
        builder.LinkedResources.Add(new MimePart("image", "svg+xml")
        {
            Content = new MimeContent(new MemoryStream(svgBytes)),
            ContentId = "svg-1@example.org",
            ContentDisposition = new ContentDisposition(ContentDisposition.Inline)
        });

        using var message = new MimeMessage
        {
            From = { MailboxAddress.Parse("sender@example.org") },
            Subject = "SVG test",
            Body = builder.ToMessageBody()
        };

        var detail = MailMessageParser.ToDetail(message, MailMessageReference.ForPop3("uid-svg"), markedAsRead: false);

        Assert.DoesNotContain("data:image/svg+xml", detail.HtmlBody!, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("cid:svg-1@example.org", detail.HtmlBody!, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("Doe, John", "john.doe@example.org")]
    [InlineData("Team: NT106", "nt106@uit.edu.vn")]
    [InlineData("Dr. Nguyen Van A", "nguyenvana@uit.edu.vn")]
    public void ReplyRecipientWithSpecialDisplayNameRemainsValidForSending(string displayName, string email)
    {
        using var message = new MimeMessage
        {
            From = { new MailboxAddress(displayName, email) },
            Subject = "Thông báo",
            Body = new TextPart("plain") { Text = "Xin chào" }
        };

        var detail = MailMessageParser.ToDetail(message, MailMessageReference.ForImap(1, 100), markedAsRead: true);
        var reply = MailMessageFactory.CreateReplyContext(detail);
        var validation = EmailClient.Validators.MailDraftValidator.Validate(new MailDraft
        {
            Recipient = reply.Recipient,
            Subject = reply.Subject,
            Body = "Đã nhận"
        });

        Assert.True(validation.IsSuccess, validation.ErrorMessage);
        Assert.Equal(email, MailboxAddress.Parse(reply.Recipient).Address);
    }

    [Fact]
    public void ReplyingToEmptySubjectMessageProducesCleanRePrefixWithoutPlaceholder()
    {
        using var message = new MimeMessage
        {
            From = { MailboxAddress.Parse("sender@example.org") },
            Subject = "",
            Body = new TextPart("plain") { Text = "Nội dung" }
        };

        var detail = MailMessageParser.ToDetail(message, MailMessageReference.ForImap(2, 100), markedAsRead: true);
        var reply = MailMessageFactory.CreateReplyContext(detail);

        Assert.Equal("Re:", reply.Subject);
    }

    [Fact]
    public void NormalizesNonStandardImageJpgInlineMimeTypeToImageJpeg()
    {
        byte[] jpegBytes = [0xFF, 0xD8, 0xFF, 0xE0];
        var builder = new BodyBuilder
        {
            HtmlBody = "<img src=\"cid:photo@example.org\" />"
        };
        builder.LinkedResources.Add(new MimePart("image", "jpg")
        {
            Content = new MimeContent(new MemoryStream(jpegBytes)),
            ContentId = "photo@example.org",
            ContentDisposition = new ContentDisposition(ContentDisposition.Inline)
        });

        using var message = new MimeMessage
        {
            From = { MailboxAddress.Parse("sender@example.org") },
            Subject = "JPG inline",
            Body = builder.ToMessageBody()
        };

        var detail = MailMessageParser.ToDetail(message, MailMessageReference.ForImap(3, 100), markedAsRead: true);

        Assert.Contains($"data:image/jpeg;base64,{Convert.ToBase64String(jpegBytes)}", detail.HtmlBody!);
    }

    [Fact]
    public void ParserFallsBackToFromWhenReplyToHasOnlyLocalOrEmptyMailboxes()
    {
        using var message = new MimeMessage
        {
            From = { new MailboxAddress("Giảng Viên", "gv@uit.edu.vn") },
            ReplyTo = { new MailboxAddress("Local", "root"), new MailboxAddress("Bounce", "") },
            Subject = "Thông báo",
            Body = new TextPart("plain") { Text = "Xin chào" }
        };

        var detail = MailMessageParser.ToDetail(message, MailMessageReference.ForImap(4, 100), markedAsRead: false);

        Assert.Equal("Giảng Viên <gv@uit.edu.vn>", detail.ReplyToAddress);
    }

    [Fact]
    public void FormatMailboxForHeaderStripsControlCharactersFromDisplayName()
    {
        var mailbox = new MailboxAddress("Alice\r\nBob\tJr", "alice@example.org");
        string formatted = MailMessageParser.FormatMailboxForHeader(mailbox);

        Assert.Equal("Alice Bob Jr <alice@example.org>", formatted);
        Assert.DoesNotContain("\r", formatted);
        Assert.DoesNotContain("\n", formatted);
        Assert.True(EmailClient.Validators.MailDraftValidator.Validate(new MailDraft { Recipient = formatted }).IsSuccess);
    }
}
