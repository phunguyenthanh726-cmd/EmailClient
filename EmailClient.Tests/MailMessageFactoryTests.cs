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

    private static async Task<MimeMessage> RoundTripAsync(MimeMessage message)
    {
        using var stream = new MemoryStream();
        await message.WriteToAsync(stream);
        stream.Position = 0;
        return await MimeMessage.LoadAsync(stream);
    }
}
