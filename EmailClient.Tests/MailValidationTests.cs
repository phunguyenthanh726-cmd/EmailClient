using EmailClient.Entities;
using EmailClient.Validators;

namespace EmailClient.Tests;

/// <summary>
/// Kiểm thử các quy tắc xác thực dữ liệu đầu vào (thông tin đăng nhập, người nhận, tệp đính kèm, ảnh nội tuyến)
/// mà không cần mở bất kỳ kết nối mạng nào.
/// </summary>
public class MailValidationTests
{
    /// <summary>
    /// Đảm bảo thông tin đăng nhập rỗng, sai cấu trúc email, nhiều địa chỉ hoặc kèm tên hiển thị đều bị từ chối.
    /// </summary>
    /// <param name="email">Chuỗi email đăng nhập thử nghiệm.</param>
    /// <param name="password">Chuỗi mật khẩu ứng dụng thử nghiệm.</param>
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

    /// <summary>
    /// Xác nhận <see cref="MailCredentials"/> chỉ cắt khoảng trắng ở hai đầu (giữ nguyên khoảng trắng bên trong)
    /// và hàm <c>ToString()</c> không bao giờ làm lộ mật khẩu ứng dụng.
    /// </summary>
    [Fact]
    public void CredentialsTrimOnlyOuterSpacesAndDoNotPrintThePassword()
    {
        var credentials = new MailCredentials(" user@example.org ", " demo value ");

        Assert.True(CredentialsValidator.Validate(credentials).IsSuccess);
        Assert.Equal("user@example.org", credentials.Email);
        Assert.Equal("demo value", credentials.AppPassword);
        Assert.DoesNotContain(credentials.AppPassword, credentials.ToString());
    }

    /// <summary>
    /// Đảm bảo biểu mẫu gửi thư chỉ chấp nhận đúng một địa chỉ người nhận hợp lệ.
    /// </summary>
    /// <param name="recipient">Chuỗi người nhận thử nghiệm không hợp lệ.</param>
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

    /// <summary>
    /// Xác nhận ứng dụng vẫn cho phép gửi thư không có tiêu đề và không có nội dung khi người nhận hợp lệ
    /// (cả địa chỉ thuần lẫn có tên hiển thị tiếng Việt).
    /// </summary>
    /// <param name="recipient">Chuỗi người nhận hợp lệ.</param>
    [Theory]
    [InlineData("user@example.org")]
    [InlineData("Nguyễn Văn An <user@example.org>")]
    public void EmptySubjectAndBodyRemainAllowed(string recipient)
    {
        var draft = new MailDraft { Recipient = recipient };
        Assert.True(MailDraftValidator.Validate(draft).IsSuccess);
    }

    /// <summary>
    /// Kiểm tra khi tệp đính kèm không tồn tại trên đĩa thì thông báo lỗi phải nêu rõ tên tệp bị thiếu.
    /// </summary>
    [Fact]
    public void MissingAttachmentIsIdentifiedByName()
    {
        string fileName = Path.GetRandomFileName();
        var draft = new MailDraft { Recipient = "user@example.org", AttachmentPaths = [fileName] };

        var result = MailDraftValidator.Validate(draft);

        Assert.False(result.IsSuccess);
        Assert.Contains(fileName, result.ErrorMessage);
    }

    /// <summary>
    /// Xác nhận ảnh nội tuyến (<c>cid:</c>) bắt buộc phải đi kèm chế độ HTML và tệp ảnh phải thực sự tồn tại.
    /// </summary>
    /// <param name="isHtml">Trạng thái bật/tắt chế độ gửi HTML.</param>
    /// <param name="error">Từ khóa tiếng Việt kỳ vọng xuất hiện trong thông báo lỗi.</param>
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

    /// <summary>
    /// Kiểm tra đường dẫn ảnh nội tuyến chỉ toàn khoảng trắng sẽ được xem như không chọn ảnh,
    /// trong khi đường dẫn tệp đính kèm trống sẽ bị từ chối rõ ràng.
    /// </summary>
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
