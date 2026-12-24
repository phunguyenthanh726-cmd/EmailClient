using EmailClient.Entities;
using EmailClient.Validators;

namespace EmailClient.Tests;

public class MailValidationTests
{
    [Theory]
    [InlineData("", "demo")]
    [InlineData("  ", "demo")]
    [InlineData("name", "demo")]
    [InlineData("user@", "demo")]
    [InlineData("@example.org", "demo")]
    [InlineData("a@example.org, b@example.org", "demo")]
    [InlineData("Tên <user@example.org>", "demo")]
    [InlineData("user@example.org", "  ")]
    public void InvalidCredentialsAreRejected(string email, string password)
    {
        var result = CredentialsValidator.Validate(new MailCredentials(email, password));

        Assert.False(result.IsSuccess);
        Assert.NotEmpty(result.ErrorMessage);
    }

    [Fact]
    public void CredentialsTrimOnlyOuterSpacesAndDoNotPrintThePassword()
    {
        var credentials = new MailCredentials(" user@example.org ", " demo value ");

        Assert.True(CredentialsValidator.Validate(credentials).IsSuccess);
        Assert.Equal("user@example.org", credentials.Email);
        Assert.Equal("demo value", credentials.AppPassword);
        Assert.DoesNotContain(credentials.AppPassword, credentials.ToString());
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("user")]
    [InlineData("invalid@")]
    [InlineData("first@example.org, second@example.org")]
    public void AMessageRequiresExactlyOneRecipient(string recipient)
    {
        var draft = new MailDraft { Recipient = recipient };
        Assert.False(MailDraftValidator.Validate(draft).IsSuccess);
    }

    [Theory]
    [InlineData("user@example.org")]
    [InlineData("Nguyễn Văn An <user@example.org>")]
    public void EmptySubjectAndBodyRemainAllowed(string recipient)
    {
        var draft = new MailDraft { Recipient = recipient };
        Assert.True(MailDraftValidator.Validate(draft).IsSuccess);
    }

    [Fact]
    public void MissingAttachmentIsIdentifiedByName()
    {
        string fileName = Path.GetRandomFileName();
        var draft = new MailDraft { Recipient = "user@example.org", AttachmentPaths = [fileName] };

        var result = MailDraftValidator.Validate(draft);

        Assert.False(result.IsSuccess);
        Assert.Contains(fileName, result.ErrorMessage);
    }

    [Theory]
    [InlineData(false, "HTML")]
    [InlineData(true, "ảnh")]
    public void InlineImageRequiresHtmlAndAnExistingFile(bool isHtml, string error)
    {
        var draft = new MailDraft
        {
            Recipient = "user@example.org",
            InlineImagePath = Path.GetRandomFileName(),
            IsHtml = isHtml
        };

        var result = MailDraftValidator.Validate(draft);

        Assert.False(result.IsSuccess);
        Assert.Contains(error, result.ErrorMessage);
    }

    [Fact]
    public void WhitespaceInlineImagePathIsIgnoredAndBlankAttachmentPathIsRejected()
    {
        var validDraft = new MailDraft
        {
            Recipient = "user@example.org",
            InlineImagePath = "   ",
            IsHtml = false
        };
        var invalidAttachmentDraft = new MailDraft
        {
            Recipient = "user@example.org",
            AttachmentPaths = ["   "]
        };

        Assert.True(MailDraftValidator.Validate(validDraft).IsSuccess);
        var attachmentResult = MailDraftValidator.Validate(invalidAttachmentDraft);
        Assert.False(attachmentResult.IsSuccess);
        Assert.Contains("không hợp lệ", attachmentResult.ErrorMessage);
    }
}
